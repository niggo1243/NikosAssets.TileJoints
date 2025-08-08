using System.Linq;
using UnityEngine;

namespace NikosAssets.TileJoints
{
    public abstract class BaseTileWithJoints<TJoint, TTileWithJoints> : BaseTileWithJointsWrapper
    where TJoint : Joint
    where TTileWithJoints : BaseTileWithJoints<TJoint, TTileWithJoints>
    {
        protected override Joint[] GetAcceptedJointComponents()
        {
            return GetComponents<TJoint>().Cast<Joint>().ToArray();
        }
    }
}
