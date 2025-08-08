using System.Collections.Generic;
using System.Linq;
using NaughtyAttributes;
using Newtonsoft.Json;
using NikosAssets.Helpers;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Serialization;

namespace NikosAssets.TileJoints
{
    public abstract class BaseTileWithJointsWrapper : BaseNotesMono
    {
        [BoxGroup(HelperConstants.ATTRIBUTE_FIELD_BOXGROUP_EVENTS)]
        public UnityEvent<BaseTileWithJointsWrapper> OnTileSetupComplete;
        
        [FormerlySerializedAs("OnJointBroken")] 
        [BoxGroup(HelperConstants.ATTRIBUTE_FIELD_BOXGROUP_EVENTS)]
        public UnityEvent<float, Joint, BaseTileWithJointsWrapper, BaseTileWithJointsWrapper> OnSelfJointBroken;
        
        [BoxGroup(HelperConstants.ATTRIBUTE_FIELD_BOXGROUP_EVENTS)]
        public UnityEvent<float, Joint, BaseTileWithJointsWrapper, BaseTileWithJointsWrapper> OnOtherJointBroken;
        
        [BoxGroup(HelperConstants.ATTRIBUTE_FIELD_BOXGROUP_EVENTS)]
        public UnityEvent<BaseTileWithJointsWrapper> OnAllJointsBroken;

        [BoxGroup(HelperConstants.ATTRIBUTE_FIELD_BOXGROUP_EVENTS)]
        public UnityEvent<BaseTileWithJointsWrapper> OnTileDestroyed;
        
        [BoxGroup(HelperConstants.ATTRIBUTE_FIELD_BOXGROUP_SETTINGS)]
        public Rigidbody body;
        
        public Dictionary<Joint, BaseTileWithJointsWrapper> connectionsMap = new Dictionary<Joint, BaseTileWithJointsWrapper>();

        public Vector2Int TilePosition
        {
            get;
            set;
        }
        
        public bool OriginalUseGravity
        {
            get;
            set;
        }
        
        public float OriginalMass
        {
            get;
            set;
        }

        public bool HasConnections => connectionsMap.Count > 0;

        protected void OnDestroy()
        {
            OnTileDestroyed.Invoke(this);
        }
        
        protected virtual void HandleJointBroken(float breakForce, Joint brokenJoint)
        {
            foreach (Joint joint in connectionsMap.Keys.ToArray())
            {
                //safety removal
                if (joint == null)
                {
                    //hack fix of broken joint removed too early by unity... probably when multiple joints break at the same time...
                    if (connectionsMap.TryGetValue(joint, out BaseTileWithJointsWrapper otherTile) && otherTile != this)
                    {
                        //called a bit too early, but necessary
                        OnSelfJointBroken.Invoke(breakForce, null, this, otherTile);
                        otherTile.OnOtherJointBreak(breakForce, brokenJoint);
                    }
                    
                    connectionsMap.Remove(joint);
                }
                
                if (joint != brokenJoint)
                    continue;

                var brokenConnection = connectionsMap[joint];
                //Debug.Log("this: " + name + " removed other from map: " + brokenConnection.name);
                connectionsMap.Remove(joint);
                //Debug.Log("joint removed form map!");
                
                if (brokenConnection == this)
                    continue;

                //notify other!
                //Debug.Log($"notify other! from: {name}, to: {brokenConnection.name}");
                brokenConnection.OnOtherJointBreak(breakForce, brokenJoint);
            }
            
            if (!HasConnections)
                OnAllJointsBroken.Invoke(this);
            
            bool hasVerticalDownConnection = connectionsMap.Any(kvp =>
            {
                var tile = kvp.Value;
                return tile.TilePosition.y < TilePosition.y && kvp.Key != null && kvp.Key.axis.x != 0;
            });
            if (hasVerticalDownConnection)
                return;

            body.mass = OriginalMass;
            body.useGravity = OriginalUseGravity;
        }

        protected virtual void OnOtherJointBreak(float breakForce, Joint otherJoint)
        {
            HandleJointBroken(breakForce, otherJoint);
            OnOtherJointBroken.Invoke(breakForce, otherJoint, this, otherJoint.GetComponent<BaseTileWithJointsWrapper>());
        }

        protected abstract Joint[] GetAcceptedJointComponents(); 
        
        protected virtual void OnJointBreak(float breakForce)
        {
            Joint foundBrokenJoint = null;
            foreach (Joint joint in GetAcceptedJointComponents())
            {
                float bForce = joint.breakForce;
                float bTorque = joint.breakTorque;
                
                if (joint.currentForce.sqrMagnitude < (bForce * bForce)
                    && joint.currentTorque.sqrMagnitude < (bTorque * bTorque))
                    continue;

                foundBrokenJoint = joint;
            }

            //not the accepted broken joint type found!
            if (foundBrokenJoint == null)
            {
                Debug.Log("broken joint not found!");
                return;
            }
            HandleJointBroken(breakForce, foundBrokenJoint);
            OnSelfJointBroken.Invoke(breakForce, foundBrokenJoint, this, foundBrokenJoint.connectedBody.GetComponent<BaseTileWithJointsWrapper>());
        }
        
        public override string ToString()
        {
            Dictionary<string, string> rootTilesToTileListConnections = new Dictionary<string, string>();
            foreach (var (key, value) in connectionsMap)
            {
                rootTilesToTileListConnections.Add("tile: " + key.name, "connectsTo: " + value.name);
            }

            return JsonConvert.SerializeObject(rootTilesToTileListConnections, Formatting.Indented);
        }
        
#if UNITY_EDITOR
        [Button("Log TileMaps", EButtonEnableMode.Playmode)]
        private void Button_LogTileMaps()
        {
            Debug.Log(ToString());
        }
#endif
    }
}
