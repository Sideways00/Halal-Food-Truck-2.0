using System;
using Unity.Cinemachine;
using UnityEngine;

public class CustomerMovement : MonoBehaviour
{
    public float moveSpeed = 2f;
    private Vector3 targetPosition;
    private bool moving = false;
    private bool leaving = false;
    public System.Action OnCustomerLeft;
    public Action OnReachedStop;
    public void GoToStop(Transform stop)
    {
        targetPosition = stop.position;
        moving = true;
        leaving = false;
    }
    public void LeaveCustomer(Vector3 exitPosition)
    {
        targetPosition = exitPosition;
        moving = true;
        leaving = true;
    }
    
    void Update()
    {
        if (!moving) return;
        transform.position = Vector3.MoveTowards(transform.position, targetPosition, moveSpeed * Time.deltaTime);   
        if (Vector3.Distance(transform.position, targetPosition) < 0.02f)
        {
            moving = false;
            if (leaving)
            {
                OnCustomerLeft?.Invoke();
                Destroy(gameObject);
            }
            else
            {
                OnReachedStop?.Invoke();
            }
        }
    }
}
