using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WFC.Core.Geom;
using WFC.Core.Structs;

namespace WFC.Core.Solver
{
    public class Context
    {
        public LabelMap labelMap;
        public FeatureMap featureMap;
        public Library blockLibrary;


        public List<Block> runtimeBlocks;



        private Context()
        {
          
           
        }

        public Context(LabelMap labelMap, FeatureMap featureMap, Library blockLibrary, bool blockWithFlip=false, bool blockWithRotation=false)
        {
            this.labelMap = labelMap;
            this.featureMap = featureMap;
            this.blockLibrary = blockLibrary;

            this.runtimeBlocks= blockLibrary.CreateBlockListWithVariants( blockWithFlip, blockWithRotation);
        }

        public bool HasInitialized
        {
            get => labelMap != null && featureMap != null&&blockLibrary!=null;
        }

    }
}
