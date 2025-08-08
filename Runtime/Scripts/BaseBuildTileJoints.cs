using System.Linq;
using NaughtyAttributes;
using NikosAssets.Helpers;
using UnityEngine;
using UnityEngine.Events;

namespace NikosAssets.TileJoints
{
    public abstract class BaseBuildTileJoints<TJoint, TTileWithJoints> : BaseNotesMono
    where TJoint : Joint
    where TTileWithJoints : BaseTileWithJoints<TJoint, TTileWithJoints>
    {
        [BoxGroup(HelperConstants.ATTRIBUTE_FIELD_BOXGROUP_EVENTS)]
        public UnityEvent<TileGroupManager> OnTileGroupManagerCreated;
        
        [BoxGroup(HelperConstants.ATTRIBUTE_FIELD_BOXGROUP_SETTINGS)]
        public TTileWithJoints refTile;
        [BoxGroup(HelperConstants.ATTRIBUTE_FIELD_BOXGROUP_SETTINGS)]
        public Transform parent;

        [BoxGroup(HelperConstants.ATTRIBUTE_FIELD_BOXGROUP_SETTINGS)]
        public Vector2 tileSizeXY = Vector2.one;
        [BoxGroup(HelperConstants.ATTRIBUTE_FIELD_BOXGROUP_SETTINGS)]
        public float tileOffsetPosY = 1;
        [BoxGroup(HelperConstants.ATTRIBUTE_FIELD_BOXGROUP_SETTINGS)]
        public Vector3 tileOffsetLocalEuler = new Vector3(90, 0, 0);

        [BoxGroup(HelperConstants.ATTRIBUTE_FIELD_BOXGROUP_SETTINGS)]
        public Vector3 lowerHJAnchor = new Vector3(0, -1, 0);
        
        [BoxGroup(HelperConstants.ATTRIBUTE_FIELD_BOXGROUP_SETTINGS)]
        public Vector3 verticalHJAxis = Vector3.right;

        [BoxGroup(HelperConstants.ATTRIBUTE_FIELD_BOXGROUP_SETTINGS)]
        public int tileWidth = 2;
        
        [BoxGroup(HelperConstants.ATTRIBUTE_FIELD_BOXGROUP_SETTINGS)]
        public int tileHeight = 3;

        [BoxGroup(HelperConstants.ATTRIBUTE_FIELD_BOXGROUP_SETTINGS)]
        public bool useGravityForUpperTiles = false;
        
        [BoxGroup(HelperConstants.ATTRIBUTE_FIELD_BOXGROUP_SETTINGS)]
        public bool reduceMassByHeight = true;

        [HideInInspector]
        public TileGroupManager tileGroupManager;
        
        public abstract void CopyJointSettings(TJoint targetJ, TJoint sourceJ);

        protected virtual void OnDestroy()
        {
            tileGroupManager?.Dispose();
        }

        public virtual void Build()
        {
            Vector3 currentTilePos =
                new Vector3(-tileWidth * tileSizeXY.x * .5f, tileOffsetPosY, 0);
            TTileWithJoints[,] tileGrid = new TTileWithJoints[tileHeight, tileWidth];

            TJoint refHJ = refTile.GetComponent<TJoint>();

            for (int i = 0; i < tileHeight; i++)
            {
                for (int k = 0; k < tileWidth; k++)
                {
                    // Instantiate and position the current tile
                    TTileWithJoints currentTile = Instantiate(refTile, parent);
                    currentTile.name = $"{refTile.name}_x:{k},y:{i}";

                    Transform currentTileTrans = currentTile.transform;
                    currentTileTrans.localEulerAngles = tileOffsetLocalEuler;
                    currentTileTrans.localPosition = currentTilePos;

                    Rigidbody currentTileRB = currentTile.body;
                    currentTile.OriginalMass = currentTileRB.mass;
                    currentTile.OriginalUseGravity = currentTileRB.useGravity;
                    currentTile.TilePosition = new Vector2Int(k, i);

                    // Get the existing hinge joint from the prefab
                    TJoint currentTileJ = currentTile.GetComponent<TJoint>();
                    currentTile.connectionsMap[currentTileJ] = currentTile;
                    //its just a stacked stick!
                    if (tileWidth < 2 ||
                        //since a new prev HJ is added for the current tile, no need to have one with no connections in the outer borders!
                        k < 1)
                    {
                        currentTile.connectionsMap.Remove(currentTileJ);
                        DestroyImmediate(currentTileJ);
                    }

                    tileGrid[i, k] = currentTile;

                    if (k > 0)
                    {
                        TTileWithJoints prevTile = tileGrid[i, k - 1];

                        // Connect the current tile's hinge joint to the previous tile
                        currentTileJ.anchor = refHJ.anchor;
                        currentTile.connectionsMap[currentTileJ] = prevTile;
                        currentTileJ.connectedBody = prevTile.body;

                        // Add a new hinge joint for the next prev connection
                        TJoint previousTileJ = prevTile.gameObject.AddComponent<TJoint>();
                        CopyJointSettings(previousTileJ, refHJ);

                        previousTileJ.anchor = -currentTileJ.anchor;
                        prevTile.connectionsMap[previousTileJ] = currentTile;
                        previousTileJ.connectedBody = currentTileRB;
                    }

                    if (i > 0)
                    {
                        TTileWithJoints prevLowerTile = tileGrid[i - 1, k];

                        currentTileRB.useGravity &= useGravityForUpperTiles;
                        if (reduceMassByHeight)
                            currentTileRB.mass /= i + 1;

                        // Add a new hinge joint for the upper connection
                        TJoint currentTileLowerJ = currentTileTrans.gameObject.AddComponent<TJoint>();
                        CopyJointSettings(currentTileLowerJ, refHJ);
                        currentTile.connectionsMap[currentTileLowerJ] = prevLowerTile;

                        currentTileLowerJ.anchor = lowerHJAnchor;
                        currentTileLowerJ.axis = verticalHJAxis;
                        currentTileLowerJ.connectedBody = prevLowerTile.body;

                        // Ensure the prev y tile also connects back to this tile
                        TJoint previousTileUpperJ = prevLowerTile.gameObject.AddComponent<TJoint>();
                        CopyJointSettings(previousTileUpperJ, refHJ);
                        prevLowerTile.connectionsMap[previousTileUpperJ] = currentTile;

                        previousTileUpperJ.anchor = -currentTileLowerJ.anchor;
                        previousTileUpperJ.axis = verticalHJAxis;
                        previousTileUpperJ.connectedBody = currentTileRB;
                    }

                    currentTile.OnTileSetupComplete.Invoke(currentTile);

                    // Update the currentTilePos for the next tile in the row
                    currentTilePos.x += tileSizeXY.x;
                }

                // Reset currentTilePos.x for the next row and move down by tile height
                currentTilePos.x = -tileWidth * tileSizeXY.x * .5f;
                currentTilePos.y += tileSizeXY.y;
            }

            tileGroupManager?.Dispose();
            //finally create a tilegroupmanager and tell the world about it!
            tileGroupManager = new TileGroupManager(tileGrid.Cast<BaseTileWithJointsWrapper>().ToList());
            OnTileGroupManagerCreated.Invoke(tileGroupManager);
        }

#if UNITY_EDITOR
        [Button("Build")]
        private void Button_Build()
        {
            Debug.Log("Build!");
            Build();
        }

        [Button("Log TileGroups", EButtonEnableMode.Playmode)]
        private void Button_LogTileGroups()
        {
            foreach (TileGroup tileGroup in tileGroupManager.currentTileGroups)
            {
                Debug.Log(tileGroup.ToString());
            }
        }
#endif
    }
}
