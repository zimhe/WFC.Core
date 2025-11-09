using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;

namespace WFC.Core.Structs
{
    public struct Node: IEquatable<Node>
    {
        public int X { get; set; }
        public int Y { get; set; }
        public int Z { get; set; }


        public Node(int xyz)
        {
            X = xyz;
            Y = xyz;
            Z = xyz;
        }

        public Node(int x, int y,int z)
        {
            X = x;
            Y = y;
            Z = z;
        }


        


        public override string ToString()
        {
            return $"({X}, {Y}, {Z})";
        }

        public bool Equals(Node other)
        {
            return X == other.X && Y == other.Y && Z == other.Z;
        }

        public override bool Equals(object obj)
        {
            return obj is Node other && Equals(other);
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(X, Y, Z);
        }

        public static bool operator ==(Node left, Node right)
        {
            return left.Equals(right);
        }

        public static bool operator !=(Node left, Node right)
        {
            return !(left == right);
        }

        // 加法运算符 - Node + Node
        public static Node operator +(Node left, Node right)
        {
            return new Node(left.X + right.X, left.Y + right.Y, left.Z + right.Z);
        }

        // 减法运算符 - Node - Node
        public static Node operator -(Node left, Node right)
        {
            return new Node(left.X - right.X, left.Y - right.Y, left.Z - right.Z);
        }

        // 乘法运算符 - Node * 标量
        public static Node operator *(Node node, int scalar)
        {
            return new Node(node.X * scalar, node.Y * scalar, node.Z * scalar);
        }

        // 乘法运算符 - Node * 标量
        public static Node operator *(Node node, float scalar)
        {
            return new Node(
                (int)Math.Floor(node.X * scalar),
                (int)Math.Floor(node.Y * scalar),
                (int)Math.Floor(node.Z * scalar)
            );
        }

        // 乘法运算符 - 标量 * Node
        public static Node operator *(int scalar, Node node)
        {
            return node * scalar;
        }

        // 除法运算符 - Node / 标量
        public static Node operator /(Node node, int divisor)
        {
            return new Node(node.X / divisor, node.Y / divisor, node.Z / divisor);
        }

        public static Node operator /(Node node, float divisor)
        {
            return new Node(
                (int)Math.Floor(node.X / divisor),
                (int)Math.Floor(node.Y / divisor),
                (int)Math.Floor(node.Z / divisor)
            );
        }

        // 取负运算符
        public static Node operator -(Node node)
        {
            return new Node(-node.X, -node.Y, -node.Z);
        }


        public List<Node> GetNeighbors()
        {
            return new List<Node>
            {
                new Node(X + 1, Y, Z), // East
                new Node(X - 1, Y, Z), // West
                new Node(X, Y + 1, Z), // South
                new Node(X, Y - 1, Z), // North
                new Node(X, Y, Z + 1), // Up
                new Node(X, Y, Z - 1)  // Down
            };
        }
    }
}
