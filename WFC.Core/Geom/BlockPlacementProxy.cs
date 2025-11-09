using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WFC.Core.Solver;
using WFC.Core.Structs;

namespace WFC.Core.Geom
{
    public class BlockPlacementProxy
    {
        public Node Location;

        public Dictionary<Face, FaceConstraint> FaceConstraints;

        FaceConstraintChange faceConstraintChangeState;

        FeatureConsistencyChange featureConsistencyChangeState;

        public List<Feature> features;

        public HashSet<string> featureConsistencyMap;

        bool solved = false;

        public PotentialSolutions solutions;

        Block block;

        public BlockPlacementProxy()
        {
            FaceConstraints = new Dictionary<Face, FaceConstraint>();
            features = new List<Feature>();
            featureConsistencyMap = new HashSet<string>();
            faceConstraintChangeState = FaceConstraintChange.Empty;
            featureConsistencyChangeState = FeatureConsistencyChange.Empty;
        }

        public Block GetBlock
        {
            get { return block; }
        }

        public bool IsSolved
        {
            get { return solved; }
        }

        public void SetSolvedState(bool isSolved)
        {
            solved = isSolved;
        }


        public void SetBlock(Block block, Action<Node, Block> OnSetBlock = null)
        {
            this.block = block;
            solved = true;
            OnSetBlock?.Invoke(this.Location, block);
        }

        public bool CheckLabels(Block block, Context context)
        {
            if (context.HasInitialized)
            {
                //Internal function to check single face label
                bool CheckFaceLabel(Face f, FaceConstraint constraint)
                {
                    string label = constraint.label;
                    string blockLabel = block.FaceLabels[f];
                    var openess = constraint.openess;

                    if (f == Face.Up || f == Face.Down)
                    {
                        var rotation = constraint.rotation;
                        var flip = constraint.flip;

                        var blockRotation = block.Rotation;
                        var blockFlip = block.Flip;

                        if (blockRotation != rotation || blockFlip != flip)
                        {
                            return false;
                        }
                    }


                    bool labelMatch = context.labelMap.CompareLabels(label, blockLabel);

                    if (!labelMatch)
                    {
                        return false;
                    }

                    return true;
                }

                //only check the faces that has assigned label
                foreach (var item in FaceConstraints)
                {
                    Face f = item.Key;
                    var constraint = item.Value;

                    if (!CheckFaceLabel(f, constraint))
                    {
                        return false;
                    }
                }

                if (!faceConstraintChangeState.IsEmpty)
                {
                    Face face = faceConstraintChangeState.face;
                    var constraint = faceConstraintChangeState.constraintState;

                    if (!CheckFaceLabel(face, constraint))
                    {
                        return false;
                    }
                }

                return true;
            }
            return false;
        }


        public bool CheckOpenesses(Block block, Context context)
        {
            if (context.HasInitialized)
            {
                bool CheckFaceOpeness(Face f, FaceConstraint constraint)
                {
                    string blockLabel = block.FaceLabels[f];
                    var openess = constraint.openess;
                    if (openess == LabelOpeness.Unset)
                    {
                        return true;
                    }
                    var labelObj = context.labelMap.GetLabel(blockLabel);
                    if (labelObj != null)
                    {
                        return openess == labelObj.openess;
                    }
                    else
                    {
                        return false;
                    }
                }

                foreach (var face in FaceConstraints)
                {
                    Face f = face.Key;
                    var constraint = face.Value;

                    if (!CheckFaceOpeness(f, constraint))
                    {
                        return false;
                    }
                }

                if (!faceConstraintChangeState.IsEmpty)
                {
                    Face face = faceConstraintChangeState.face;
                    var constraint = faceConstraintChangeState.constraintState;
                    if (!CheckFaceOpeness(face, constraint))
                    {
                        return false;
                    }
                }

                return true;
            }

            return false;

        }


        public bool CheckFeatureConsistency(Block block, bool strict = false)
        {
            HashSet<string> consistencyMap;

            if (!featureConsistencyChangeState.IsEmpty)
            {
                consistencyMap = featureConsistencyChangeState.changedConsistencyMap;
            }
            else
            {
                consistencyMap = featureConsistencyMap;
            }

            if (consistencyMap == null || consistencyMap.Count == 0)
            {
                return true;
            }


            foreach (var f in block.Features)
            {
                if (f.type == FeatureType.Categorical)
                {
                    if (strict)
                    {
                        if (!consistencyMap.Contains(f.name))
                        {
                            return false;
                        }
                    }
                    else
                    {
                        if (consistencyMap.Contains(f.name))
                        {
                            return true;
                        }
                    }
                }
            }

            return true;
        }


        public double CheckFeatureDeviation(Block block)
        {
            double totalDeviation = 0.0;
            if (features.Count == 0)
            {
                return totalDeviation;
            }

            foreach (var f in features)
            {
                if (f.type == FeatureType.Numeric)
                {
                    var constraintFeature = block.Features.Find(feat => feat.name == f.name);
                    if (constraintFeature != null)
                    {
                        double deviation = Math.Abs(constraintFeature.value - f.value);
                        totalDeviation += deviation;
                    }
                    else
                    {
                        totalDeviation += Math.Abs(f.value);
                    }
                }
                else
                {
                    //categorical features are not considered for deviation
                }
            }

            return totalDeviation;
        }

        public void SetFaceConstraintChange(Face face, string label, RotationTurns rotation = RotationTurns.R0, FlipAxis flip = FlipAxis.None, LabelOpeness openess = LabelOpeness.Unset)
        {

            if (FaceConstraints.TryGetValue(face, out var constraint))
            {
                constraint.label = label;
                constraint.rotation = rotation;
                constraint.flip = flip;

                // set openess only if it is unset or new openess is not unset, protect existing openess setup
                if (constraint.openess == LabelOpeness.Unset)
                {
                    constraint.openess = openess;
                }
                else if (openess != LabelOpeness.Unset)
                {
                    constraint.openess = openess;
                }

                faceConstraintChangeState = new FaceConstraintChange(face, constraint, ChangeActionType.Modify);
                return;
            }
            else
            {
                var newConstraint = new FaceConstraint(label, rotation, flip);
                faceConstraintChangeState = new FaceConstraintChange(face, newConstraint, ChangeActionType.Add);
            }
        }


        /// <summary>
        /// Set the face openness 
        /// </summary>
        /// <param name="face"></param>
        /// <param name="openness"></param>
        public void SetFaceOpenessDirect(Face face, LabelOpeness openness)
        {
            if (FaceConstraints.TryGetValue(face, out var constraint))
            {
                constraint.openess = openness;
                FaceConstraints[face] = constraint;
                return;
            }
            else
            {
                FaceConstraints[face] = new FaceConstraint("")
                {
                    openess = openness
                };
            }
        }

        public void SetFeatureConsistencyMapChange(IEnumerable<string> featureKeys)
        {
            if (featureConsistencyMap == null || featureConsistencyMap.Count == 0)
            {
                featureConsistencyChangeState = new FeatureConsistencyChange(featureKeys, ChangeActionType.Add);
                return;
            }
            else
            {
                HashSet<string> currentMap = new HashSet<string>(featureConsistencyMap);
                currentMap.IntersectWith(featureKeys);
                featureConsistencyChangeState = new FeatureConsistencyChange(currentMap, ChangeActionType.Modify);

            }
        }

        public int UpdateSelections(Context context, bool checkFeatureConsistency = false, bool checkOpeness = false)
        {
            if (solutions.CandidateBlockIndices == null)
            {
                solutions.CandidateBlockIndices = new List<int>();
            }

            solutions.CandidateBlockIndices.Clear();
            var blocks = context.runtimeBlocks;

            int selectionCount = 0;

            for (int i = 0; i < blocks.Count; i++)
            {
                var block = blocks[i];

                if (CheckLabels(block, context))
                {
                    if (checkOpeness)
                    {
                        if (!CheckOpenesses(block, context))
                        {
                            continue;
                        }
                    }
                    if (checkFeatureConsistency)
                    {
                        if (!CheckFeatureConsistency(block))
                        {
                            continue;
                        }
                    }
                    solutions.CandidateBlockIndices.Add(i);
                    selectionCount++;
                }
            }

            return selectionCount;
        }

        public void ApplyModifiedChanges()
        {
            if (!faceConstraintChangeState.IsEmpty)
            {
                var action = faceConstraintChangeState.action;
                var face = faceConstraintChangeState.face;
                var constraint = faceConstraintChangeState.constraintState;
                switch (action)
                {
                    case ChangeActionType.Add:
                    case ChangeActionType.Modify:
                        FaceConstraints[face] = constraint;
                        break;
                    case ChangeActionType.Remove:
                        FaceConstraints.Remove(face);
                        break;
                    default:
                        break;
                }
                faceConstraintChangeState = FaceConstraintChange.Empty;
            }

            if (!featureConsistencyChangeState.IsEmpty)
            {
                var action = featureConsistencyChangeState.action;
                var consistencyMap = featureConsistencyChangeState.changedConsistencyMap;
                switch (action)
                {
                    case ChangeActionType.Add:
                    case ChangeActionType.Modify:
                        featureConsistencyMap = new HashSet<string>(consistencyMap);
                        break;
                    case ChangeActionType.Remove:
                        featureConsistencyMap.Clear();
                        break;
                    default:
                        break;
                }
                featureConsistencyChangeState = FeatureConsistencyChange.Empty;
            }
        }

        public void ExpireModifiedChanges()
        {
            faceConstraintChangeState = FaceConstraintChange.Empty;
            featureConsistencyChangeState = FeatureConsistencyChange.Empty;
            solutions.CandidateBlockIndices.Clear();
        }
    }


    public struct FaceConstraint
    {
        public string label;
        public RotationTurns rotation;
        public FlipAxis flip;
        public LabelOpeness openess;

        public FaceConstraint(string label)
        {
            this.label = label;
            this.rotation = RotationTurns.R0;
            this.openess = LabelOpeness.Unset;
            this.flip = FlipAxis.None;
        }

        public FaceConstraint(string label, RotationTurns rotation)
        {
            this.label = label;
            this.rotation = rotation;
            this.openess = LabelOpeness.Unset;
            this.flip = FlipAxis.None;
        }

        public FaceConstraint(string label, RotationTurns rotation, FlipAxis flip)
        {
            this.label = label;
            this.rotation = rotation;
            this.openess = LabelOpeness.Unset;
            this.flip = flip;
        }

        public FaceConstraint(string label, RotationTurns rotation, FlipAxis flip, LabelOpeness openess)
        {
            this.label = label;
            this.rotation = rotation;
            this.openess = openess;
            this.flip = flip;
        }

        public FaceConstraint(string label, RotationTurns rotation, LabelOpeness openess)
        {
            this.label = label;
            this.rotation = rotation;
            this.openess = openess;
            this.flip = FlipAxis.None;
        }

        public FaceConstraint(LabelOpeness openess)
        {
            this.label = "";
            this.rotation = RotationTurns.R0;
            this.flip = FlipAxis.None;
            this.openess = openess;
        }

        public FaceConstraint Clone()
        {
            return new FaceConstraint(label, rotation, flip, openess);
        }

        public static FaceConstraint Unset
        {
            get
            {
                return new FaceConstraint("unset");
            }
        }

        public bool IsUnset
        {
            get => label == "unset";
        }
    }

    public struct FaceConstraintChange
    {
        public Face face;
        public ChangeActionType action;
        public FaceConstraint constraintState;

        public FaceConstraintChange(Face face, FaceConstraint constraint, ChangeActionType actionType)
        {
            this.face = face;
            this.constraintState = constraint;
            this.action = actionType;
        }

        public FaceConstraintChange(Face face, ChangeActionType action)
        {
            this.face = face;
            this.constraintState = FaceConstraint.Unset;
            this.action = action;
        }

        public bool IsEmpty
        {
            get
            {
                return constraintState.IsUnset && action == ChangeActionType.None && face == Face.Unset;
            }
        }

        public static FaceConstraintChange Empty => new FaceConstraintChange(Face.Unset, ChangeActionType.None);
    }

    public struct FeatureConsistencyChange
    {
        public HashSet<string> changedConsistencyMap;
        public ChangeActionType action;

        public FeatureConsistencyChange(IEnumerable<string> consistencyMapState, ChangeActionType actionType)
        {
            this.changedConsistencyMap = new HashSet<string>(consistencyMapState);
            this.action = actionType;
        }

        public FeatureConsistencyChange(ChangeActionType action)
        {
            this.changedConsistencyMap = new HashSet<string>();
            this.action = action;
        }

        public bool IsEmpty
        {
            get
            {
                return changedConsistencyMap.Count == 0 && action == ChangeActionType.None;
            }
        }

        public static FeatureConsistencyChange Empty => new FeatureConsistencyChange(ChangeActionType.None);
    }

    public enum ChangeActionType
    {
        Add = 0,// Add new constraint
        Modify = 1, // Modify existing constraint
        Remove = 2, // Remove constraint
        None = 3// No action
    }

    public struct PotentialSolutions
    {
        public List<int> CandidateBlockIndices;

        public PotentialSolutions(List<int> blockIndices)
        {
            this.CandidateBlockIndices = blockIndices;
        }

        public int Count
        {
            get
            {
                if (CandidateBlockIndices == null)
                {
                    return -1;
                }
                return CandidateBlockIndices.Count;
            }
        }

        public void Remove(int blockIndexs)
        {
            CandidateBlockIndices.Remove(blockIndexs);
        }
    }


}
