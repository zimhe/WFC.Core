using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WFC.Core.Geom;
using WFC.Core.Structs;
using WFC.Core.Utils;

namespace WFC.Core.Solver
{
    public static class SolverUtils
    {

        /// <summary>
        /// Propagate constraints from a solved node to its unsolved neighbors
        /// </summary>
        /// <param name="solver">The solver instance object </param>
        /// <param name="node">The location of the node to propegate</param>
        /// <exception cref="Exception"></exception>
        public static void TryPropagateConstraints(IWFCSolver solver, Node node,Dictionary<Node, Face> neighbourNodesToFace, out bool hasFutureConflict)
        {
            var context = solver.SolverContext;
            hasFutureConflict = false;
            if (!context.HasInitialized)
            {
                throw new Exception("Context not initialized");
            }
            var blockHolderDict = solver.BlockProxyDict;
            var solvedNodes = solver.SolvedNodes;
            var conflictNodes = solver.ConflictNodes;
            if (!blockHolderDict.ContainsKey(node))
            {
                hasFutureConflict = true;
                return;
            }

            var currentBlockHolder = blockHolderDict[node];

            var currentBlock = currentBlockHolder.GetBlock;

   

            foreach (var item in neighbourNodesToFace)
            {
                Node neighborNode = item.Key;
                Face face = item.Value;
              
                if (!blockHolderDict.ContainsKey(neighborNode) || solvedNodes.Contains(neighborNode)||conflictNodes.Contains(neighborNode))
                {
                    continue;
                }

                var neighborBlockHolder = blockHolderDict[neighborNode];
                string label = currentBlock.FaceLabels[face];

                Face oppositeFace = face.Opposite();
                RotationTurns rotation = currentBlock.Rotation;
                FlipAxis flip = currentBlock.Flip;

                if (face == Face.Up || face == Face.Down)
                {
                    neighborBlockHolder.SetFaceConstraintChange(oppositeFace, label, rotation);
                }
                else
                {
                    neighborBlockHolder.SetFaceConstraintChange(oppositeFace, label);
                }

                foreach (var feature in currentBlock.Features)
                {
                    if (feature.type == FeatureType.Categorical)
                    {
                        var consistencyMap = context.featureMap.consistentMap[feature.name];
                        neighborBlockHolder.SetFeatureConsistencyMapChange(consistencyMap);
                    }
                }

                int selectionCount=neighborBlockHolder.UpdateSelections(context,solver.CheckFeatureConsistency,solver.CheckOpeness);

                if (selectionCount <= 0)
                {
                    hasFutureConflict = true;
                    return;
                }
            }
        }


        /// <summary>
        /// Step function for internal use by the solver
        /// </summary>
        /// <param name="solver"></param>
        public static void StepInternal(IWFCSolver solver)
        {
            if (solver.IsSolved)
            {
                return;
            }

            if(solver.ToSolveNodes.Count==0)
            {
                if(solver.PendingNodes.Count==0)
                {
                    solver.SetSolvedState(true);
                    return;
                }
            }

            var nodeToSolve = solver.Select();

            var blockProxy = solver.BlockProxyDict[nodeToSolve];

            var solutions = blockProxy.solutions;

            if(solutions.Count <= 0)
            {
                //Skip this node as it has no valid selections
                solver.ToSolveNodes.Remove(nodeToSolve);

                return;
            }

            var context = solver.SolverContext;

            var blocks=context.runtimeBlocks;

            var sortedSelections = solutions.CandidateBlockIndices.OrderBy(bi => solver.Evaluate(nodeToSolve, blocks[bi]));

            var neighbourNodesToFace = FindNeighbourNodes(solver, nodeToSolve);

            int selectedBlockIndex = -1;

            foreach (int blockIndex in sortedSelections)
            {
                TryPropagateConstraints(solver, nodeToSolve,neighbourNodesToFace,out bool hasFutureConflict);

                if (hasFutureConflict)
                {
                    continue;
                }

                selectedBlockIndex = blockIndex;

                break;
            }

            if (selectedBlockIndex < 0)
            {
                //Conflict occurred
                solver.ConflictNodes.Add(nodeToSolve);
                solver.ToSolveNodes.Remove(nodeToSolve);

                foreach(var item in neighbourNodesToFace)
                {
                    Node neighborNode = item.Key;
                    var neighborBlockProxy = solver.BlockProxyDict[neighborNode];

                    neighborBlockProxy.ExpireModifiedChanges();
                    neighborBlockProxy.UpdateSelections(context, solver.CheckFeatureConsistency, solver.CheckOpeness);
                }
                return;
            }

            blockProxy.SetBlock(blocks[selectedBlockIndex], solver.OnSetBlock);
            blockProxy.SetSolvedState(true);
            solver.SolvedNodes.Add(nodeToSolve);
            solver.ToSolveNodes.Remove(nodeToSolve);

            blockProxy.solutions.Remove(selectedBlockIndex);

            foreach (var item in neighbourNodesToFace)
            {
                Node neighborNode = item.Key;
                var neighborBlockProxy = solver.BlockProxyDict[neighborNode];

                solver.PendingNodes.Remove(neighborNode);
                solver.ToSolveNodes.Add(neighborNode);

                neighborBlockProxy.ApplyModifiedChanges();
                //neighborBlockProxy.UpdateSelections(context, solver.CheckFeatureConsistency, solver.CheckOpeness);
            }
        }

        /// <summary>
        /// Find unsolved neighbour nodes of a given node
        /// </summary>
        /// <param name="solver"></param>
        /// <param name="node"></param>
        /// <returns></returns>
        public static Dictionary<Node, Face> FindNeighbourNodes(IWFCSolver solver, Node node)
        {
            var neighbourDict = new Dictionary<Node, Face>();
            foreach (Face face in Enum.GetValues(typeof(Face)))
            {
                Node neighborNode = node.NeighbourToFace(face);

                if (!solver.BlockProxyDict.ContainsKey(neighborNode) || solver.SolvedNodes.Contains(neighborNode) || solver.ConflictNodes.Contains(neighborNode))
                {
                    continue;
                }

                neighbourDict[neighborNode] = face;
            }
            return neighbourDict;
        }



    }
}
