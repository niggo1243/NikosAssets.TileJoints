using System.Collections.Generic;
using NaughtyAttributes;
using NikosAssets.Helpers;
using UnityEngine;

namespace NikosAssets.TileJoints
{
    public class CacheAndCloneJoints : BaseNotesMono
    {
        [SerializeField]
        [BoxGroup(HelperConstants.ATTRIBUTE_FIELD_BOXGROUP_EDITORONLY)]
        private List<CharacterJoint> _cachedCharacterJoints = new List<CharacterJoint>();
        
        [SerializeField]
        [BoxGroup(HelperConstants.ATTRIBUTE_FIELD_BOXGROUP_EDITORONLY)]
        private List<HingeJoint> _cachedHingeJoints = new List<HingeJoint>();
        
        [SerializeField]
        [BoxGroup(HelperConstants.ATTRIBUTE_FIELD_BOXGROUP_EDITORONLY)]
        private List<SpringJoint> _cachedSpringJoints = new List<SpringJoint>();
        
        [SerializeField]
        [BoxGroup(HelperConstants.ATTRIBUTE_FIELD_BOXGROUP_EDITORONLY)]
        private List<ConfigurableJoint> _cachedConfigurableJoints = new List<ConfigurableJoint>();

        public CharacterJoint CloneCharacterJoint(CharacterJoint joint)
        {
            CharacterJoint newJoint;
            JointHelper.CopyCharacterJointSettings(newJoint = joint.gameObject.AddComponent<CharacterJoint>(), joint);
            return newJoint;
        }
        
        public HingeJoint CloneHingeJoint(HingeJoint joint)
        {
            HingeJoint newJoint;
            JointHelper.CopyHingeJointSettings(newJoint = joint.gameObject.AddComponent<HingeJoint>(), joint);
            return newJoint;
        }
        
        public SpringJoint CloneSpringJoint(SpringJoint joint)
        {
            SpringJoint newJoint;
            JointHelper.CopySpringJointSettings(newJoint = joint.gameObject.AddComponent<SpringJoint>(), joint);
            return newJoint;
        }
        
        public ConfigurableJoint CloneConfigurableJoint(ConfigurableJoint joint)
        {
            ConfigurableJoint newJoint;
            JointHelper.CopyConfigurableJointSettings(newJoint = joint.gameObject.AddComponent<ConfigurableJoint>(), joint);
            return newJoint;
        }
        
        public Joint CloneJoint(Joint joint)
        {
            Joint newJoint = null;
            switch (joint)
            {
                case CharacterJoint charJoint:
                    newJoint = CloneCharacterJoint(charJoint);
                    break;
                case HingeJoint hJoint:
                    newJoint = CloneHingeJoint(hJoint);
                    break;
                case SpringJoint springJoint:
                    newJoint = CloneSpringJoint(springJoint);
                    break;
                case ConfigurableJoint configJoint:
                    newJoint = CloneConfigurableJoint(configJoint);
                    break;
                default:
                    Debug.LogError("no suitable joint found!");
                    break;
            }
                
            return newJoint;
        }

        public void CloneJointsCached()
        {
            for (int i = 0; i < _cachedCharacterJoints.Count; i++)
            {
                Joint oldJoint = _cachedCharacterJoints[i];
                _cachedCharacterJoints[i] = CloneCharacterJoint(_cachedCharacterJoints[i]);
                Destroy(oldJoint);
            }

            for (int i = 0; i < _cachedHingeJoints.Count; i++)
            {
                Joint oldJoint = _cachedHingeJoints[i];
                _cachedHingeJoints[i] = CloneHingeJoint(_cachedHingeJoints[i]);
                Destroy(oldJoint);
            }

            for (int i = 0; i < _cachedSpringJoints.Count; i++)
            {
                Joint oldJoint = _cachedSpringJoints[i];
                _cachedSpringJoints[i] = CloneSpringJoint(_cachedSpringJoints[i]);
                Destroy(oldJoint);
            }

            for (int i = 0; i < _cachedConfigurableJoints.Count; i++)
            {
                Joint oldJoint = _cachedConfigurableJoints[i];
                _cachedConfigurableJoints[i] = CloneConfigurableJoint(_cachedConfigurableJoints[i]);
                Destroy(oldJoint);
            }
        }

        public void CloneJointsDynamic()
        {
            foreach (Joint joint in GetComponentsInChildren<Joint>(true))
            {
                CloneJoint(joint);
                Destroy(joint);
            }
        }

        [Button("Cache Joints")]
        public void CacheJoints()
        {
            _cachedCharacterJoints.Clear();
            _cachedHingeJoints.Clear();
            _cachedSpringJoints.Clear();
            _cachedConfigurableJoints.Clear();
            
            foreach (Joint joint in GetComponentsInChildren<Joint>(true))
            {
                switch (joint)
                {
                    case CharacterJoint charJoint:
                        _cachedCharacterJoints.Add(charJoint);
                        break;
                    case HingeJoint hJoint:
                        _cachedHingeJoints.Add(hJoint);
                        break;
                    case SpringJoint springJoint:
                        _cachedSpringJoints.Add(springJoint);
                        break;
                    case ConfigurableJoint configJoint:
                        _cachedConfigurableJoints.Add(configJoint);
                        break;
                    default:
                        Debug.LogError("no suitable joint found!");
                        break;
                }
            }
            
#if UNITY_EDITOR
            if (!Application.isPlaying)
                UnityEditor.EditorUtility.SetDirty(this);
#endif
        }
    }
}
