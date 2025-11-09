using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;
using WFC.Core.Structs;

namespace WFC.Core.Geom
{
    [JsonSerializable(typeof(Block))]
    public class Block
    {
        public Dictionary<Face, string> FaceLabels { get; set; }

        public List<Feature> Features;

        public RotationTurns Rotation = RotationTurns.R0;
        public FlipAxis Flip= FlipAxis.None;

        public string ModelName { get; set; } = "";

        public Block()
        {
            FaceLabels = new Dictionary<Face, string>
            {
                { Face.North, "" },
                { Face.East, "" },
                { Face.South, "" },
                { Face.West, "" },
                { Face.Up, "" },
                { Face.Down, "" }
            };

            Features = new List<Feature>();
        }

        /// <summary>
        /// Get a rotated variant of this block, rotated clockwise by rotationTurns * 90 degrees around the Up axis.
        /// </summary>
        /// <param name="rotationTurns"></param>
        /// <returns></returns>
        public Block RotationVariant(RotationTurns rotation)
        {
            Block variant=this.Clone();

            variant.Rotation = rotation;

            foreach(var item in FaceLabels)
            {
                Face F = item.Key;
                string label = item.Value;
                Face rotatedFace = RotateFaceClockwise(F, rotation);

                variant.FaceLabels[rotatedFace] = label;
            }

            return variant;
        }

        public Block FlipVariant(FlipAxis flip)
        {
            Block variant = this.Clone();
            variant.Flip=flip;

            foreach(var item in FaceLabels)
            {
                Face F = item.Key;
                string label = item.Value;
                Face flippedFace = FlipFace(F, flip);
                variant.FaceLabels[flippedFace] = label;
            }
            return variant;

        }


        /// <summary>
        /// Create a deep copy of this block.
        /// </summary>
        /// <returns></returns>
        public Block Clone()
        {
            Block b = new Block();

            b.CopyFrom(this);

            return b;
        }


        /// <summary>
        /// Copy data from another block into this block.
        /// </summary>
        /// <param name="other"></param>
        public void CopyFrom(Block other)
        {
            this.ModelName = other.ModelName;
            this.Rotation = other.Rotation;
            this.FaceLabels = new Dictionary<Face, string>(other.FaceLabels);
            this.Features = new List<Feature>(other.Features);
        }


        static Face RotateFaceClockwise(Face face, RotationTurns rotation)
        {
            int rotationTurns = (int)rotation;

            Face[] horizontalFaces = new Face[] { Face.North, Face.East, Face.South, Face.West };
            if (!horizontalFaces.Contains(face))
            {
                return face; // Up and Down faces remain unchanged
            }
            int index = Array.IndexOf(horizontalFaces, face);
            int rotatedIndex = (index + rotationTurns) % horizontalFaces.Length;
            return horizontalFaces[rotatedIndex];
        }

        static Face FlipFace(Face face, FlipAxis flip)
        {
            if (flip == FlipAxis.None)
            {
                return face;
            }
            switch (face)
            {
                case Face.North:
                    return flip == FlipAxis.Horizontal ? Face.South : Face.North;
                case Face.South:
                    return flip == FlipAxis.Horizontal ? Face.North : Face.South;
                case Face.East:
                    return flip == FlipAxis.Vertical ? Face.West : Face.East;
                case Face.West:
                    return flip == FlipAxis.Vertical ? Face.East : Face.West;
                case Face.Up:
                case Face.Down:
                    return face; // Up and Down faces remain unchanged
                default:
                    return face;
            }
        }
    }
}
