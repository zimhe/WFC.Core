using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;
using WFC.Core.Structs;

namespace WFC.Core.Geom
{
    [JsonSerializable(typeof(Library))]
    public class Library
    {
        public string BaseModelPath { get; set; } = "";
        public List<Block> Blocks { get; set; }




        /// <summary>
        /// Create all variant blocks (flip and rotation) of a block
        /// </summary>
        /// <param name="block"></param>
        /// <param name="returnSourceBlock"></param>
        /// <returns></returns>
        public static IEnumerable<Block> CreateRotationVariantBlocks(Block block, bool returnSourceBlock = false)
        {
            foreach (RotationTurns rotation in Enum.GetValues(typeof(RotationTurns)))
            {
                if (rotation == RotationTurns.R0)
                {
                    if (returnSourceBlock)
                    {
                        yield return block;
                    }
                    continue;
                }
                yield return block.RotationVariant(rotation);
            }
        }

        /// <summary>
        /// Create flip variants of a block
        /// </summary>
        /// <param name="block"></param>
        /// <param name="returnSourceBlock"></param>
        /// <returns></returns>
        public static IEnumerable<Block> CreateFlipVariantBlocks(Block block, bool returnSourceBlock = false)
        {

            foreach (FlipAxis flip in Enum.GetValues(typeof(FlipAxis)))
            {
                if (flip == FlipAxis.None)
                {
                    if (returnSourceBlock)
                    {
                        yield return block;
                    }
                    continue;
                }
                yield return block.FlipVariant(flip);
            }
        }


        /// <summary>
        /// Create a list of blocks with flip and rotation variants
        /// </summary>
        /// <param name="blocks"></param>
        /// <param name="withFlip"></param>
        /// <param name="withRotation"></param>
        /// <returns></returns>
        public List<Block> CreateBlockListWithVariants(bool withFlip = false, bool withRotation = false)
        {
            if (!withFlip && !withRotation)
            {
                return Blocks;
            }

            List<Block> result = new List<Block>();

            result.AddRange(Blocks);

            int count = result.Count;

            if (withFlip)
            {
                List<Block> flipVariants = new List<Block>();
                foreach (var block in result)
                {
                    var variants = CreateFlipVariantBlocks(block);
                    flipVariants.AddRange(variants);
                }

                result.AddRange(flipVariants);
            }


            if (withRotation)
            {
                List<Block> rotationVariants = new List<Block>();
                foreach (var block in result)
                {
                    var variants = CreateRotationVariantBlocks(block);
                    rotationVariants.AddRange(variants);
                }
                result.AddRange(rotationVariants);
            }

            return result;
        }



    }
}
