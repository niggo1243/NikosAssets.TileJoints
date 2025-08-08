using System.Collections.Generic;
using NaughtyAttributes;
using NikosAssets.Helpers;
using UnityEngine;

namespace NikosAssets.TileJoints.Test
{
    public class TileGroupVisualizerTest : BaseTileGroupManagerObserver
    {
        [BoxGroup(HelperConstants.ATTRIBUTE_FIELD_BOXGROUP_SETTINGS)]
        public Material templateMaterial;

        private Material _brokenTileMat;
        
        public override void Init(TileGroupManager manager)
        {
            base.Init(manager);
            
            _brokenTileMat = Instantiate(templateMaterial);
            _brokenTileMat.color = Color.black;
            
            manager.currentTileGroups.ForEach(SetTileGroupMaterialsWithARandomColor);
        }

        public void SetTileGroupMaterialsWithARandomColor(TileGroup tileGroup)
        {
            Material clonedMat = Instantiate(templateMaterial);
            clonedMat.color = Random.ColorHSV(
                0, 1, 
                1, 1, 
                1, 1, 
                1, 1);
                
            SetMaterialToTileRenderers(clonedMat, tileGroup.GetTiles<BaseTileWithJointsWrapper>());
        }

        private void SetMaterialToTileRenderers(Material mat, BaseTileWithJointsWrapper[] tiles)
        {
            foreach (BaseTileWithJointsWrapper tile in tiles)
                tile.GetComponentInChildren<Renderer>(true).sharedMaterial = mat;
        }

        protected override void OnTileGroupSplit(TileGroup fromOldTG, List<TileGroup> newTileGroups)
        {
            newTileGroups.ForEach(SetTileGroupMaterialsWithARandomColor);
        }

        protected override void OnSingleTileCompletelyBroken(TileGroup brokenTG, BaseTileWithJointsWrapper brokenTile)
        {
            SetMaterialToTileRenderers(_brokenTileMat, new BaseTileWithJointsWrapper[]{brokenTile});
        }
    }
}
