using System;
using System.Collections.Generic;
using NaughtyAttributes;
using NikosAssets.Helpers;
using NikosAssets.Helpers.Interfaces;
using UnityEngine;

namespace NikosAssets.TileJoints
{
    public class RotateTileGroupsToLookAtTargetTransformMono : BaseTileGroupManagerObserver, IDisposable, ITickDeltaTime
    {
        [BoxGroup(HelperConstants.ATTRIBUTE_FIELD_BOXGROUP_SETTINGS)]
        public float speed;

        [BoxGroup(HelperConstants.ATTRIBUTE_FIELD_BOXGROUP_SETTINGS)]
        public RotateTileGroup rotateTileGroup;

        [BoxGroup(HelperConstants.ATTRIBUTE_FIELD_BOXGROUP_SETTINGS)]
        public Transform target;
        
        public override void Init(TileGroupManager manager)
        {
            rotateTileGroup = new RotateTileGroup()
            {
                speed = speed
            };

            base.Init(manager);
        }

        protected override void OnSingleTileCompletelyBroken(TileGroup brokenTG, BaseTileWithJointsWrapper brokenTile)
        {
        }

        protected override void OnTileGroupSplit(TileGroup fromOldTG, List<TileGroup> newTileGroups)
        {
        }

        public void Tick(float deltaTime)
        {
            rotateTileGroup.deltaTime = deltaTime;
            rotateTileGroup.speed = speed;
            
            tileGroupManager.currentTileGroups.ForEach(tg => rotateTileGroup.RotateToLookAtPoint(tg, target.position));
        }
    }
}
