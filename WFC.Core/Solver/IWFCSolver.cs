using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WFC.Core.Geom;
using WFC.Core.Structs;

namespace WFC.Core.Solver
{
   public  interface IWFCSolver
    {
        public HashSet<Node> AllNodes { get; }
        public HashSet<Node> SolvedNodes { get; }
        public HashSet<Node> PendingNodes { get; }
        public HashSet<Node> ToSolveNodes { get; }
        public HashSet<Node> ConflictNodes { get; }

        public Context SolverContext { get; }

        public Dictionary<Node, BlockPlacementProxy> BlockProxyDict { get; } 

        public void Step();

        public void Init();

        public void Reset();

        public double Evaluate(Node location, Block block);

        public bool IsSolved { get; }

        public void SetSolvedState(bool isSolved);

        public bool BoundsConstrained { get; }

        public bool CheckOpeness { get; }

        public bool CheckFeatureConsistency { get; }

        public void OnSetBlock(Node location, Block block);

        public Node Select();
    }
}
