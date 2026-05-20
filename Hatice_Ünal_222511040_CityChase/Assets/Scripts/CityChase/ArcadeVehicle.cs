using UnityEngine;

namespace CityChase
{
    [RequireComponent(typeof(Rigidbody))]
    public sealed class ArcadeVehicle : MonoBehaviour
    {
        private Rigidbody body;
        private float throttleInput;
        private float steerInput;
        private bool brakeInput;

        private float forwardAcceleration = 56f;
        private float reverseAcceleration = 24f;
        private float maxForwardSpeed = 46f;
        private float maxReverseSpeed = 18f;
        private float turnSpeed = 145f;
        private float grip = 13f;
        private float downforce = 14f;
        private float brakeDeceleration = 90f;
        private float coastDeceleration = 16f;
        private float steeringAssist = 1.15f;
        private float highSpeedTurnDamping = 0.7f;
        private float steeringResponse = 8f;
        private float airControlFactor = 0.22f;
        private float groundProbeDistance = 1.55f;
        private float sidewaysSpeedLimit = 6f;
        private bool isGrounded;

        public float Speed => body == null ? 0f : new Vector3(body.velocity.x, 0f, body.velocity.z).magnitude;
        public Rigidbody Body => body;

        public void Configure(
            float forwardAccelerationValue,
            float reverseAccelerationValue,
            float maxForwardSpeedValue,
            float turnSpeedValue,
            float gripValue)
        {
            forwardAcceleration = forwardAccelerationValue;
            reverseAcceleration = reverseAccelerationValue;
            maxForwardSpeed = maxForwardSpeedValue;
            turnSpeed = turnSpeedValue;
            grip = gripValue;

            float speedRatio = Mathf.InverseLerp(40f, 120f, maxForwardSpeedValue);
            brakeDeceleration = Mathf.Lerp(105f, 168f, speedRatio);
            coastDeceleration = Mathf.Lerp(14f, 22f, speedRatio);
            downforce = Mathf.Lerp(16f, 34f, speedRatio);
            steeringAssist = Mathf.Lerp(2.5f, 1.25f, speedRatio);
            highSpeedTurnDamping = Mathf.Lerp(1f, 0.58f, speedRatio);
            steeringResponse = Mathf.Lerp(7f, 10f, speedRatio);
            sidewaysSpeedLimit = Mathf.Lerp(5.5f, 8.8f, speedRatio);
        }

        private void Awake()
        {
            body = GetComponent<Rigidbody>();
            if (body.isKinematic)
            {
                body.isKinematic = false;
            }

            body.centerOfMass = new Vector3(0f, -0.35f, 0.05f);
            body.maxAngularVelocity = 6f;
        }

        public void SetInput(float throttle, float steer, bool brake)
        {
            throttleInput = Mathf.Clamp(throttle, -1f, 1f);
            steerInput = Mathf.Clamp(steer, -1f, 1f);
            brakeInput = brake;
        }

        private void FixedUpdate()
        {
            if (body == null)
            {
                return;
            }

            if (body.isKinematic)
            {
                body.isKinematic = false;
                if (body.isKinematic)
                {
                    return;
                }
            }

            isGrounded = Physics.Raycast(
                body.worldCenterOfMass + Vector3.up * 0.3f,
                Vector3.down,
                groundProbeDistance,
                Physics.DefaultRaycastLayers,
                QueryTriggerInteraction.Ignore);

            Vector3 localVelocity = transform.InverseTransformDirection(body.velocity);

            ApplyDrive(localVelocity.z);
            ApplyRollingResistance(localVelocity.z);
            ApplyLateralGrip(localVelocity.x);
            ApplySteering(localVelocity.z);
            ApplyDownforce();
            ClampVelocity();
            StabilizeBody();
        }

        private void ApplyDrive(float forwardSpeed)
        {
            float groundFactor = isGrounded ? 1f : airControlFactor;
            if (groundFactor <= 0f)
            {
                return;
            }

            if (brakeInput)
            {
                if (Mathf.Abs(forwardSpeed) > 0.05f)
                {
                    body.AddForce(
                        transform.forward * (-Mathf.Sign(forwardSpeed) * brakeDeceleration * groundFactor),
                        ForceMode.Acceleration);
                }

                return;
            }

            if (Mathf.Abs(throttleInput) < 0.01f)
            {
                return;
            }

            if (throttleInput > 0f)
            {
                if (forwardSpeed >= maxForwardSpeed)
                {
                    return;
                }

                body.AddForce(transform.forward * (throttleInput * forwardAcceleration * groundFactor), ForceMode.Acceleration);
                return;
            }

            if (forwardSpeed <= -maxReverseSpeed)
            {
                return;
            }

            body.AddForce(transform.forward * (throttleInput * reverseAcceleration * groundFactor), ForceMode.Acceleration);
        }

        private void ApplyRollingResistance(float forwardSpeed)
        {
            if (Mathf.Abs(forwardSpeed) < 0.05f)
            {
                return;
            }

            if (!brakeInput && Mathf.Abs(throttleInput) > 0.05f)
            {
                return;
            }

            float resistance = brakeInput ? brakeDeceleration * 0.55f : coastDeceleration;
            float groundFactor = isGrounded ? 1f : 0.2f;
            body.AddForce(
                transform.forward * (-Mathf.Sign(forwardSpeed) * resistance * groundFactor),
                ForceMode.Acceleration);
        }

        private void ApplySteering(float forwardSpeed)
        {
            float speedMagnitude = Mathf.Abs(forwardSpeed);
            if (speedMagnitude < 0.5f || Mathf.Abs(steerInput) < 0.01f)
            {
                return;
            }

            float speedRatio = Mathf.Clamp01(speedMagnitude / Mathf.Max(maxForwardSpeed, 1f));
            float direction = Mathf.Sign(forwardSpeed);
            float steerScale = Mathf.Lerp(steeringAssist, highSpeedTurnDamping, speedRatio);
            float targetYawRate = steerInput * turnSpeed * Mathf.Deg2Rad * steerScale * direction;
            float groundFactor = isGrounded ? 1f : airControlFactor;
            float yawDifference = targetYawRate - body.angularVelocity.y;

            body.AddTorque(Vector3.up * (yawDifference * steeringResponse * groundFactor), ForceMode.Acceleration);
        }

        private void ApplyLateralGrip(float sidewaysSpeed)
        {
            float gripStrength = isGrounded ? grip : grip * 0.2f;
            body.AddForce(-transform.right * sidewaysSpeed * gripStrength, ForceMode.Acceleration);
        }

        private void ApplyDownforce()
        {
            if (!isGrounded)
            {
                return;
            }

            float speed = Speed;
            if (speed < 1f)
            {
                return;
            }

            body.AddForce(Vector3.down * (downforce * speed * 0.35f), ForceMode.Acceleration);
        }

        private void ClampVelocity()
        {
            Vector3 localVelocity = transform.InverseTransformDirection(body.velocity);
            localVelocity.z = Mathf.Clamp(localVelocity.z, -maxReverseSpeed, maxForwardSpeed);
            localVelocity.x = Mathf.Clamp(localVelocity.x, -sidewaysSpeedLimit, sidewaysSpeedLimit);

            Vector3 clampedVelocity = transform.TransformDirection(new Vector3(localVelocity.x, 0f, localVelocity.z));
            clampedVelocity.y = body.velocity.y;
            body.velocity = clampedVelocity;
        }

        private void StabilizeBody()
        {
            Vector3 angularVelocity = body.angularVelocity;
            angularVelocity.x = 0f;
            angularVelocity.z = 0f;
            angularVelocity.y = Mathf.Clamp(angularVelocity.y, -6f, 6f);
            body.angularVelocity = angularVelocity;
        }
    }
}
