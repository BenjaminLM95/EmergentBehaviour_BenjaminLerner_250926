using System;
using Unity.VisualScripting;
using UnityEngine;

public class Boid : MonoBehaviour
{
       
    public Vector2 currentMovement = new Vector2();
    public Vector2 steetingMovement = new Vector2();

    public float separationDistance = 1.5f;
    public float alignmentDistance = 3f;
    public float cohesionDistance = 3f;

    public Vector2 velocity;
    public Vector2 acceleration;

    [Header("Serialized Parameters")]
    [SerializeField] private float rotationSpeed;
    [SerializeField] private float speed = 5f;
    [SerializeField] private float weightSeparation = 1.0f;
    [SerializeField] private float weightCohesion = 1.0f;
    [SerializeField] private float weightAlignment = 1.0f;

    [Header("References")]
    [SerializeField] private BoidManager boidManager; 


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        // Give the boid a random direction
        velocity = new Vector2(UnityEngine.Random.Range(-1f, 1f), UnityEngine.Random.Range(-1f, 1f)).normalized * speed;
        
        rotationSpeed = 720;
        boidManager = UnityEngine.Object.FindFirstObjectByType<BoidManager>();

        //weightSeparation = Random.Range(100, 200) / 100;
        //weightCohesion = Random.Range(100, 200) / 100;
        //weightSeparation = Random.Range(100, 200) / 100; 


    }

    // Update is called once per frame
    void Update()
    {
        acceleration = Vector2.zero;  // Restart the accelaration

        // The acceleration change depending of the separation, cohesion and alignment logic
        acceleration += getSeparationMovement() * weightSeparation;
        acceleration += getCohesionMovement() * weightCohesion;
        acceleration += getAlignmentMovement() * weightAlignment;
                

        velocity += acceleration * Time.deltaTime; 

        velocity = Vector2.ClampMagnitude(velocity, speed);


        // Keep the boids on screen
        KeepBoidInBounds();

        // Logic for rotate
        Vector2 movementDirection = velocity.normalized;
        if (movementDirection != Vector2.zero) 
        {
            Quaternion toRotation = Quaternion.LookRotation(Vector3.forward, movementDirection);
            transform.rotation = Quaternion.RotateTowards(transform.rotation, toRotation, rotationSpeed * Time.deltaTime);
        }

        transform.Translate(velocity * Time.deltaTime);

        //showVelocity();       
                
    }

    public Vector2 getAlignmentMovement() 
    {

        Vector2 steering = Vector2.zero;
        int count = 0;

        //Check if there is list of boids exists and contain at least one boids
        if (boidManager.boidList.Count > 0 && boidManager.boidList != null)
        {
            try
            {
                foreach (Boid other in boidManager.boids)
                {
                    // Get the distance from each boid and select the ones that are in range of this boid
                    float distance = Vector2.Distance(transform.position, other.transform.position);
                    if (distance > 0 && distance < alignmentDistance)
                    {
                        steering += other.velocity;   //Accumulate the selected boids' velocities
                        count++;
                    }
                }
            }
            catch (Exception e) { Console.WriteLine(e.Message); }
        }

        // Avoid doing that if there were any boids at all. Dividing by 0 creates a math error
        if (count > 0)
        {
            steering /= count;
            steering.Normalize();
            steering = (steering * speed) - velocity;
        }

        return steering;

    }

    public Vector2 getCohesionMovement() 
    {
        Vector2 steering = Vector2.zero;
        int count = 0;

        //Check if there is list of boids exists and contain at least one boids
        if (boidManager.boidList.Count > 0 && boidManager.boidList != null)
        {
            // Get the distance from each boid and select the ones that are in range of this boid
            foreach (var other in boidManager.boids)
            {
                try
                {
                    float distance = Vector2.Distance(transform.position, other.transform.position);
                    if (distance > 0 && distance < cohesionDistance)
                    {
                        steering += (Vector2)other.transform.position;  // Sum the total of the position of the selected boids
                        count++;
                    }
                }
                catch (Exception e) 
                {
                    Console.WriteLine(e.Message);
                }
            }
        }

        // Avoid doing that if there were any boids at all. Dividing by 0 creates a math error
        if (count > 0)
        {
            steering /= count;
            steering -= (Vector2)transform.position;
            steering.Normalize();
            steering = (steering * speed) - velocity;
        }

        return steering;
    }

    public Vector2 getSeparationMovement() 
    {
        Vector2 steeringVector = Vector2.zero;
        int count = 0;

        //Check if there is list of boids exists and contain at least one boids
        if (boidManager.boidList.Count > 0 && boidManager.boidList != null)
        {
            try
            {
                // Get the distance from each boid and select the ones that are in range of this boid
                foreach (var other in boidManager.boidList)
                {
                    float distance = Vector2.Distance(transform.position, other.transform.position);
                    if (distance > 0 && distance < separationDistance)
                    {
                        // Calculates the vector pointing away from the other boids
                        steeringVector += (Vector2)(transform.position - other.transform.position) / distance;
                        count++;
                    }
                }
            }
            catch (Exception e) { Console.WriteLine(e.Message); }
        }

        // Avoid doing that if there were any boids at all. Dividing by 0 creates a math error
        if (count > 0)
        {
            steeringVector /= count;
            steeringVector.Normalize();
            steeringVector = steeringVector * speed - velocity;
        }

        return steeringVector;
        
    }

       
    
    public void showVelocity() 
    {
        for (int i = 0; i < boidManager.boidList.Count; i++)
        {
            if (boidManager.boids[i] != this)
            {
                Debug.Log(boidManager.boids[i].currentMovement);
            }
        }
    }

    void KeepBoidInBounds()
    {
        Vector3 position = transform.position;
        Camera camera = Camera.main;

        // Get the screen bounds in world space
        Vector3 minBounds = camera.ScreenToWorldPoint(new Vector3(0, 0, 0));  // Bottom-left corner
        Vector3 maxBounds = camera.ScreenToWorldPoint(new Vector3(camera.pixelWidth, camera.pixelHeight, 0)); // Top-right corner

        // Check if the boid is out of bounds and wrap it around
        if (position.x < minBounds.x) position.x = maxBounds.x;  // Left side
        if (position.x > maxBounds.x) position.x = minBounds.x;  // Right side
        if (position.y < minBounds.y) position.y = maxBounds.y;  // Bottom side
        if (position.y > maxBounds.y) position.y = minBounds.y;  // Top side

        transform.position = position;
    }

}
