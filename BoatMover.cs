using Crest;
using System.Collections;
using UnityEngine;

namespace BorderExpander
{
    internal class BoatMover
    {
        public static bool movingBoat;
        public static IEnumerator IMoveBoat(Vector3 targetPos, Transform boat)
        {
            movingBoat = true;
            yield return new WaitUntil(() => (GameState.wasInSettingsMenu == false));

            try
            {
                GameState.recovering = true;
                //boat.GetComponent<PurchasableBoat>().LoadAsPurchased();
                var damage = boat.GetComponent<BoatDamage>();
                BoatMooringRopes ropes = boat.GetComponent<BoatMooringRopes>();
                //ropes.UnmoorAllRopes();
                var anchor = ropes.anchor;
                Vector3 anchorPos = Vector3.zero;
                if (anchor) 
                {
                    //ropes.GetAnchorController().ResetAnchor();
                    anchorPos = anchor.transform.position - boat.position;
                }

                boat.GetComponent<BoatProbes>().dontUpdateVelocity = true;
                var bs = boat.GetComponent<RigidbodySafetyMonitor>();
                if (bs != null)
                {
                    bs.enabled = false;
                }
                boat.position = FloatingOriginManager.instance.RealPosToShiftingPos(targetPos);

                if (anchor)
                {
                    anchor.GetComponent<Rigidbody>().isKinematic = true;
                    anchor.transform.position = anchorPos + boat.position;
                    anchor.GetComponent<Rigidbody>().isKinematic = false;
                }

                yield return new WaitForFixedUpdate();
                yield return new WaitForFixedUpdate();
                yield return new WaitForEndOfFrame();
                yield return new WaitForEndOfFrame();

                if (damage.sunk)
                {
                    boat.GetComponent<BoatLocalItems>().SetItemsLoaded(state: false);
                }

                yield return new WaitForFixedUpdate();
                yield return new WaitForFixedUpdate();
                yield return new WaitForEndOfFrame();
                yield return new WaitForEndOfFrame();
                if (bs != null)
                {
                    bs.enabled = true;
                }
                boat.GetComponent<BoatProbes>().dontUpdateVelocity = false;
            }
            finally
            {
                GameState.recovering = false;
                movingBoat = false;
                Debug.Log("BE: moved boat " + boat.name);
            }
        }
    }
}
