using System;
using UnityEngine;
using UnityEngine.AI;



namespace RPG.Movement
{
    public class Mover : MonoBehaviour
    {
        public NavMeshAgent agent;
        public Animator anime;

        private void Start()
        {
            agent = GetComponent<NavMeshAgent>();
            anime = GetComponent<Animator>();
        }
        private void Update()
        {
            UpdateAnimation();
        }

         public void MoveTo(Vector3 Pos)
        {
            agent.isStopped = false;
            agent.SetDestination(Pos);
            
        }

        public void Stop()
        {
            agent.isStopped = true;
        }

        private void UpdateAnimation()
        {
            Vector3 Velocity = agent.velocity;
            Vector3 LocalVel = transform.InverseTransformDirection(Velocity);
            float speed = LocalVel.z;
            anime.SetFloat("forwardSpeed", speed);

        }

       
    }

}