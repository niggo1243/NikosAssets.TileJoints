using System.Collections.Generic;
using NikosAssets.Helpers;
using UnityEngine;

namespace NikosAssets.TileJoints
{
    public abstract class BaseTileGroupManagerObserver : BaseNotesMono
    {
        [HideInInspector]
        public TileGroupManager tileGroupManager;
        
        public virtual void Init(TileGroupManager manager)
        {
            tileGroupManager = manager;
            
            Subscribe();
        }

        public virtual void Dispose()
        {
            Unsubscribe();
        }

        public virtual void Subscribe()
        {
            tileGroupManager.OnTileGroupSplit += OnTileGroupSplit;
            tileGroupManager.OnSingleTileCompletelyBroken += OnSingleTileCompletelyBroken;
        }
        
        public virtual void Unsubscribe()
        {
            tileGroupManager.OnTileGroupSplit -= OnTileGroupSplit;
            tileGroupManager.OnSingleTileCompletelyBroken -= OnSingleTileCompletelyBroken;
        }

        protected abstract void OnSingleTileCompletelyBroken(TileGroup brokenTG, BaseTileWithJointsWrapper brokenTile);

        protected abstract void OnTileGroupSplit(TileGroup fromOldTG, List<TileGroup> newTileGroups);
    }
}
