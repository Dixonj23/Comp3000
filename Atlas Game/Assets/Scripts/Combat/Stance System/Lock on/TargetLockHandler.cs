using System;
using System.Collections.Generic;
using System.ComponentModel;
using Unity.Cinemachine;
using UnityEditor.Build;
using UnityEngine;

public class TargetLockHandler : MonoBehaviour
{
    [Header("References")]
    //public TargetMe targetMe;
    [SerializeField] private Transform player;
    [SerializeField] private Animator cameraAnimator;

    [Header("Settings")]
    public bool activeTarget;
    [SerializeField][Range(5, 50)] float enemyDetectRange;
    [SerializeField] private List<Transform> nearbyTargets;
    [SerializeField] private Transform currentTarget;

    [Header("Cameras")]
    [SerializeField] private GameObject freeLookCam;
    [SerializeField] private GameObject targetLookCam;

    [Header("Cinemachine Target Group")]
    [SerializeField] private CinemachineTargetGroup targetGroup;
    [SerializeField] private Transform playerGroupTarget;

    public Transform currentGroupEnemy;

    [SerializeField] LayerMask enemyLayer;

    public static Action<bool> OnTargetLock; 

    
    void Start()
    {
        SwitchCams();
    }


    private void FixedUpdate()
    {
        //auto unlcok based on distance
        if (activeTarget)
        {
            float distance = Vector3.Distance(player.position, currentTarget.position);
            if (distance > enemyDetectRange + enemyDetectRange / 2)
            {
                TargetLock(false);
            }
        }
    }

    public void TargetLock(bool boolVal)
    {
        if (boolVal)
        {
            //Collect Targets
            CollectTargetsAndGetMostInFrontTarget(out Transform targetMostInFront);
            currentTarget = targetMostInFront;

            if (targetMostInFront != null)
            {
                currentTarget = targetMostInFront;
                activeTarget = true;

                UpdateTargetGroup(currentTarget);
                SwitchCams();
            }
        }
        else
        {
            nearbyTargets.Clear();
            activeTarget = false;

            ClearTargetGroup();
            SwitchCams();
        }

        OnTargetLock?.Invoke(activeTarget);
    }

    private void CollectTargetsAndGetMostInFrontTarget(out Transform targetMostInFront)
    {
        List<Transform> foundTargets = new List<Transform>();

        //collect nearby targets
        Collider[] enemyColliders = Physics.OverlapSphere(player.position, enemyDetectRange);
        foreach (Collider collider in enemyColliders)
        {
            if (collider.CompareTag("Enemy"))
            {
                Vector3 dirToEnemy = (collider.transform.position - player.position).normalized;
                float dot = Vector3.Dot(GetActiveCamera().transform.forward, dirToEnemy);
                if (dot > 0.5f)
                {
                    bool hitSomething = Physics.Raycast(player.position, dirToEnemy, out RaycastHit hit, enemyDetectRange);
                    //check for obstacles
                    if (hitSomething)
                    {
                        if (hit.collider == collider)
                        {
                            foundTargets.Add(collider.transform);
                        }
                    }
                    else
                    {
                        foundTargets.Add(collider.transform);
                    }
                }
            }
        }

        if (foundTargets.Count <= 0)
        {
            targetMostInFront = null;
            nearbyTargets.Clear();
            return;
        }

        //sort targets according to angle from left to right
        foundTargets.Sort((enemy, enemy2) =>
        {
            Vector3 dirToEnemy = (enemy.position - player.position).normalized;
            Vector3 dirToEnemy2 = (enemy2.position - player.position).normalized;

            float crossEnemy = Vector3.Cross(GetActiveCamera().transform.forward, dirToEnemy).y;
            float crossEnemy2 = Vector3.Cross(GetActiveCamera().transform.forward, dirToEnemy2).y;

            return crossEnemy.CompareTo(crossEnemy2);
        });

        //storing targets
        nearbyTargets = foundTargets;

        //get the index of the closest enemy
        float maxDot = -1;
        int mostFrontTargetsIndex = 0;
        for(int i = 0; i < foundTargets.Count; i++)
        {
            Vector3 dirToEnemy = (foundTargets[i].position - player.position).normalized;
            float dot = Vector3.Dot(GetActiveCamera().transform.forward, dirToEnemy);
            if (maxDot < dot)
            {
                maxDot = dot;
                mostFrontTargetsIndex = i;
            }
        }

        targetMostInFront = nearbyTargets[mostFrontTargetsIndex];

    }

    private void SwitchTarget(bool switchToLeft)
    {
        if (!activeTarget) return;

        //refresh valid targets
        CollectTargetsAndGetMostInFrontTarget(out Transform targetMostInFront);

        //if no targets
        if(nearbyTargets.Count <= 0)
        {
            TargetLock(false);
            return;
        }

        //find index of current target
        int currentTargetIndex = GetTargetIndex(currentTarget);

        if(currentTargetIndex == -1)
        {
            currentTargetIndex  = GetTargetIndex(targetMostInFront);
        }

        //find next target index
        if (switchToLeft)
        {
            if(currentTargetIndex > 0)
            {
                currentTargetIndex -= 1;
            }
            else
            {
                currentTargetIndex = 0;
            }
        }
        else
        {
            if(currentTargetIndex < nearbyTargets.Count - 1)
            {
                currentTargetIndex += 1;
            }
            else
            {
                currentTargetIndex = nearbyTargets.Count - 1;
            }
        }

        //store current target after switch
        currentTarget = nearbyTargets[currentTargetIndex];
        UpdateTargetGroup(currentTarget);

        if (currentTarget != null)
        {
            CinemachineGroupFraming cinemchineLockCamGroupFraming = targetLookCam.GetComponent<CinemachineGroupFraming>();
            cinemchineLockCamGroupFraming.Damping = 1;
        }
    }


    private void SwitchCams()
    {
        CinemachineInputAxisController axisControllerFreeLook = freeLookCam.GetComponent<CinemachineInputAxisController>();
        CinemachineCamera cinemachineFreeLookCam = freeLookCam.GetComponent<CinemachineCamera>();
        CinemachineCamera cinemachineLockCam = targetLookCam.GetComponent<CinemachineCamera>();
        CinemachineGroupFraming cinemachineLockCamGroupFraming = targetLookCam.GetComponent <CinemachineGroupFraming>();

        if(axisControllerFreeLook != null)
        {
            axisControllerFreeLook.enabled = !activeTarget; //disable/enable input based on if locked
        }

        if(activeTarget)
        {
            cinemachineLockCam.ForceCameraPosition(cinemachineFreeLookCam.State.GetFinalPosition(), cinemachineFreeLookCam.State.GetFinalOrientation());
            cameraAnimator.Play("LockedCamera");
        }
        else
        {
            cinemachineLockCamGroupFraming.Damping = 0;
            cinemachineFreeLookCam.ForceCameraPosition(cinemachineLockCam.State.GetFinalPosition(), cinemachineLockCam.State.GetFinalOrientation());
            cameraAnimator.Play("FreeLookCamera");
        }
    }

    private int GetTargetIndex(Transform target)
    {
       return nearbyTargets.IndexOf(target);
    }

    public GameObject GetActiveCamera()
    {
        if(targetLookCam.GetComponent<CinemachineCamera>().IsLive) return targetLookCam;
        if(freeLookCam.GetComponent<CinemachineCamera>().IsLive ) return freeLookCam;

        return null;
    }

    void UpdateTargetGroup(Transform enemy)
    {
        if (!targetGroup || !playerGroupTarget)
            return;

        // Ensure player is always in group
        if (targetGroup.FindMember(playerGroupTarget) < 0)
        {
            targetGroup.AddMember(playerGroupTarget, 1.4f, 0.5f);
        }

        // Remove old enemy
        if (currentGroupEnemy != null)
        {
            targetGroup.RemoveMember(currentGroupEnemy);
        }

        // Add new enemy
        currentGroupEnemy = enemy;
        if (enemy != null)
        {
            targetGroup.AddMember(enemy, 1.0f, 0.5f);
        }
    }

    void ClearTargetGroup()
    {
        if (!targetGroup)
            return;

        if (currentGroupEnemy != null)
        {
            targetGroup.RemoveMember(currentGroupEnemy);
            currentGroupEnemy = null;
        }

        // Player remains
    }


}
