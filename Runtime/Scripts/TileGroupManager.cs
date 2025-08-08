using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace NikosAssets.TileJoints
{
    [Serializable]
    public class TileGroupManager : IDisposable
    {
        public event Action<TileGroup, List<TileGroup>> OnTileGroupSplit;
        public event Action<TileGroup, BaseTileWithJointsWrapper> OnSingleTileCompletelyBroken;

        public List<BaseTileWithJointsWrapper> allTiles = new List<BaseTileWithJointsWrapper>();
        public List<TileGroup> currentTileGroups = new List<TileGroup>();

        public Dictionary<BaseTileWithJointsWrapper, List<BaseTileWithJointsWrapper>> connectionMatrix =
            new Dictionary<BaseTileWithJointsWrapper, List<BaseTileWithJointsWrapper>>();
        
        public TileGroupManager(List<BaseTileWithJointsWrapper> tiles)
        {
            allTiles = tiles;
            BuildConnections(allTiles.FirstOrDefault());
            Rebuild();
        }

        public void Rebuild()
        {
            ClearAndDisposeCurrentTileGroups();
            BuildCurrentTileGroupsFromIslands(connectionMatrix);
        }
        
        public void Rebuild(TileGroup brokenTileGroup)
        {
            if (brokenTileGroup == null)
                return;

            UnsubscribeFromTileGroup(brokenTileGroup);
            currentTileGroups.Remove(brokenTileGroup);
            
            List<TileGroup> newTileGroups = BuildCurrentTileGroupsFromIslands(brokenTileGroup.connectionMatrix);
            OnTileGroupSplit?.Invoke(brokenTileGroup, newTileGroups);
        }
        
        public void Dispose()
        {
            ClearAndDisposeCurrentTileGroups();
        }

        public void SubscribeToTileGroup(TileGroup tileGroup)
        {
            tileGroup.OnTileGroupTileJointBroken += OnTileGroupTileJointBroken;
        }
        
        public void UnsubscribeFromTileGroup(TileGroup tileGroup)
        {
            tileGroup.Dispose();
            tileGroup.OnTileGroupTileJointBroken -= OnTileGroupTileJointBroken;
        }

        public void BuildConnections(BaseTileWithJointsWrapper rootTile)
        {
            if (rootTile == null)
                return;
            
            //prevent infinite recursions
            if (connectionMatrix.ContainsKey(rootTile)) 
                return;

            List<BaseTileWithJointsWrapper> connectionsToOther = new List<BaseTileWithJointsWrapper>();
            //new connections entry + safety check for the call above
            connectionMatrix[rootTile] = connectionsToOther;
            
            //read all joint for connections to other tiles
            foreach (Joint joint in rootTile.connectionsMap.Keys)
            {
                //ignore null joints
                if (joint == null)
                    continue;
                
                //ignore non connected joints
                if (joint.connectedBody == null) 
                    continue;
                
                BaseTileWithJointsWrapper connectedTile = joint.connectedBody.GetComponent<BaseTileWithJointsWrapper>();
                //must have this component to proceed!
                if (connectedTile == null)
                    continue;
                
                //ignore self connections, if even possible
                if (connectedTile == rootTile)
                    continue;
                
                //add other tile to self (can be multiple)
                connectionsToOther.Add(connectedTile);

                //recursively build connections
                BuildConnections(connectedTile);
            }
        }
        
        public void ClearAndDisposeCurrentTileGroups()
        {
            currentTileGroups.ForEach(UnsubscribeFromTileGroup);
            currentTileGroups.Clear();
        }
        
        public void ClearEmptyIslands(
            List<Dictionary<BaseTileWithJointsWrapper, List<BaseTileWithJointsWrapper>>> islands)
        {
            for (int i = 0; i < islands.Count; i++)
            {
                var island = islands[i];
                
                //this island only had empty connections!
                if (island.Values.Sum(l => l.Count) < 1)
                    islands.RemoveAt(i--);
            }
        }
        
        public List<TileGroup> BuildCurrentTileGroupsFromIslands(Dictionary<BaseTileWithJointsWrapper, List<BaseTileWithJointsWrapper>> matrix)
        {
            DictionaryIslandFinder<BaseTileWithJointsWrapper> islandFinder =
                new DictionaryIslandFinder<BaseTileWithJointsWrapper>();
            var islands = islandFinder.FindConnectionIslands(matrix);
            ClearEmptyIslands(islands);

            List<TileGroup> newTileGroups = new List<TileGroup>();
            foreach (var island in islands)
            {
                TileGroup tileGroup = new TileGroup(island);
                currentTileGroups.Add(tileGroup);
                newTileGroups.Add(tileGroup);
                
                SubscribeToTileGroup(tileGroup);
            }

            return newTileGroups;
        }

        public bool CheckIfTileIsConnectedIn(Dictionary<BaseTileWithJointsWrapper, List<BaseTileWithJointsWrapper>> anyMatrix, BaseTileWithJointsWrapper tile)
        {
            if (tile == null)
                return false;
            
            foreach (var (key, value) in anyMatrix)
            {
                //tile still has other connections
                if (key == tile && value.Count > 0)
                    return true;

                //connections to the given tile still exist!
                if (value.Contains(tile))
                    return true;
            }

            //no connections found in this group!
            return false;
        }
        
        public bool CheckIfTileIsConnectedInGroup(TileGroup tileGroup, BaseTileWithJointsWrapper tile)
        {
            return CheckIfTileIsConnectedIn(tileGroup.connectionMatrix, tile);
        }
        
        public bool CheckIfTileIsConnectedGlobally(BaseTileWithJointsWrapper tile)
        {
            return CheckIfTileIsConnectedIn(connectionMatrix, tile);
        }
        
        private void OnTileGroupTileJointBroken(TileGroup tileGroup, BaseTileWithJointsWrapper tile, BaseTileWithJointsWrapper otherTile, Joint brokenSelfJoint)
        {
            //destroyed
            if (tile == null)
                return;
            if (otherTile == null)
                return;
            
            bool tileGroupIsSplit = false;

            var tileGroupMatrix = tileGroup.connectionMatrix;
            var tileGroupConnectionsList = tileGroupMatrix[tile];
            var globalConnectionsList = connectionMatrix[tile];
            
            //first, remove the connection from this tile
            tileGroupConnectionsList.Remove(otherTile);
            //also update the global connections list
            globalConnectionsList.Remove(otherTile);

            //check if othertile is now completely broken
            if (otherTile != null && !CheckIfTileIsConnectedGlobally(otherTile))
            {
                OnSingleTileCompletelyBroken?.Invoke(tileGroup, otherTile);
                tileGroupMatrix.Remove(otherTile);
            }

            if (!CheckIfTileIsConnectedGlobally(tile))
            {
                OnSingleTileCompletelyBroken?.Invoke(tileGroup, tile);
                tileGroupMatrix.Remove(tile);
            }
            //only rebuild when another island can be formed (not the case with a single lost tile)
            else if (otherTile == null || !otherTile.connectionsMap.ContainsValue(tile))
                tileGroupIsSplit = true;

            //this tilegroup is now empty!
            if (tileGroupMatrix.Values.Sum(l => l.Count) < 1)
            {
                UnsubscribeFromTileGroup(tileGroup);
                currentTileGroups.Remove(tileGroup);
            }
            else if (tileGroupIsSplit)
                Rebuild(tileGroup);
        }
    }
}
