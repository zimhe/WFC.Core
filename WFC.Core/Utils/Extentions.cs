using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WFC.Core.Structs;

namespace WFC.Core.Utils
{
    public static class Extentions
    {

        public static Node NeighbourToFace(this Node node, Face face)
        {
            int x = node.X;
            int y = node.Y;
            int z = node.Z;

            switch (face)
            {
                case Face.Down:
                    return new Node(x, y, z - 1);
                case Face.Up:
                    return new Node(x, y, z + 1);
                case Face.North:
                    return new Node(x, y - 1, z);
                case Face.South:
                    return new Node(x, y + 1, z);
                case Face.West:
                    return new Node(x - 1, y, z);
                case Face.East:
                    return new Node(x + 1, y, z);
                default:
                    throw new ArgumentOutOfRangeException(nameof(face), face, null);
            }
        }

        public static Face Opposite(this Face face)
        {
            switch (face)
            {
                case Face.Down:
                    return Face.Up;
                case Face.Up:
                    return Face.Down;
                case Face.West:
                    return Face.East;
                case Face.East:
                    return Face.West;
                case Face.North:
                    return Face.South;
                case Face.South:
                    return Face.West;

                default:
                    throw new ArgumentOutOfRangeException(nameof(face), face, null);
            }
        }


        
    }
}
