using System;
using System.Collections.Generic;
using System.Linq;
using Newtonsoft.Json;
using UnityEngine;

namespace NikosAssets.TileJoints
{
    [Serializable]
    public class TileGroup
    {
        [Flags]
        public enum TileGroupCorner
        {
            UpperLeft = 1,
            UpperRight = 2,
            LowerRight = 4,
            LowerLeft = 8,
            
            Left = UpperLeft | LowerLeft,
            Right = UpperRight | LowerRight,
            Upper = UpperLeft | UpperRight,
            Lower = LowerLeft | LowerRight,
        }
        
        public event Action<TileGroup, BaseTileWithJointsWrapper, BaseTileWithJointsWrapper, Joint> OnTileGroupTileJointBroken;
        
        public Dictionary<BaseTileWithJointsWrapper, List<BaseTileWithJointsWrapper>> connectionMatrix =
            new Dictionary<BaseTileWithJointsWrapper, List<BaseTileWithJointsWrapper>>();

        public TileGroup(Dictionary<BaseTileWithJointsWrapper, List<BaseTileWithJointsWrapper>> matrix)
        {
            connectionMatrix = matrix;
            foreach (BaseTileWithJointsWrapper tile in connectionMatrix.Keys)
                tile.OnSelfJointBroken.AddListener(OnTileSelfJointBroken);
        }

        public void Dispose()
        {
            foreach (BaseTileWithJointsWrapper tile in connectionMatrix.Keys)
            {
                //destroyed tile
                if (tile == null)
                    continue;
                tile.OnSelfJointBroken.RemoveListener(OnTileSelfJointBroken);
            }
        }
        
        private void OnTileSelfJointBroken(float breakForce, Joint brokenJoint, BaseTileWithJointsWrapper selfTile, BaseTileWithJointsWrapper otherTile)
        {
            OnTileGroupTileJointBroken?.Invoke(this, selfTile, otherTile, brokenJoint);
        }
        
        public Vector3 GetCenterOfMass()
        {
            //TODO clamp center of mass by half tile size / consider max width & height of existing tiles, even if not in every row!
            
            Vector3 sum = Vector3.zero;
            int tileAmount = connectionMatrix.Count;
            if (tileAmount < 1)
                return Vector3.zero;
            
            foreach (Transform tileTransform in GetTileTransforms())
                sum += tileTransform.position;
            
            return sum / tileAmount;
        }

        public Transform[] GetTileTransforms()
        {
            return connectionMatrix.Keys.Select(tile => tile.transform).ToArray();
        }

        public Rigidbody[] GetTileRigidBodies()
        {
            return connectionMatrix.Keys.Select(tile => tile.body).ToArray();
        }

        public TTile[] GetTiles<TTile>() where TTile : BaseTileWithJointsWrapper
        {
            return connectionMatrix.Keys.Select(tile => tile as TTile).ToArray();
        }

        public TTile GetCornerTile<TTile>(TileGroupCorner corner) where TTile : BaseTileWithJointsWrapper
        {
            Vector2Int tilePosition = Vector2Int.zero;
            
            //vertical corner
            TTile[] allTilesInGroup = GetTiles<TTile>();
            if (TileGroupCorner.Upper.HasFlag(corner))
                tilePosition.y = allTilesInGroup.Max(tile => tile.TilePosition.y);
            else
                tilePosition.y = allTilesInGroup.Min(tile => tile.TilePosition.y);

            //filter out that row, as corner tiles can be missing!
            allTilesInGroup = allTilesInGroup.Where(tile => tile.TilePosition.y == tilePosition.y).ToArray();
            //horizontal corner
            if (TileGroupCorner.Right.HasFlag(corner))
                tilePosition.x = allTilesInGroup.Max(tile => tile.TilePosition.x);
            else
                tilePosition.x = allTilesInGroup.Min(tile => tile.TilePosition.x);

            return allTilesInGroup.First(tile => tile.TilePosition == tilePosition);
        }

        public override string ToString()
        {
            Dictionary<string, string> rootTilesToTileListConnections = new Dictionary<string, string>();
            rootTilesToTileListConnections.Add("root-tile-amounts", connectionMatrix.Count.ToString());
            rootTilesToTileListConnections.Add("connections-to-other-amounts", connectionMatrix.Values.Sum(l => l.Count).ToString());
            foreach (var (key, value) in connectionMatrix)
            {
                string nameList = string.Join(", ", value.Select(v => v.name));
                rootTilesToTileListConnections.Add("tile: " + key.name, "connectsTo: " + nameList);
            }

            return JsonConvert.SerializeObject(rootTilesToTileListConnections, Formatting.Indented);
        }
    }
}
