using UnityEngine;
using RevoBattle.Player;
using RevoBattle.Combat;
using RevoBattle.Audio;

namespace RevoBattle.UI
{
    public sealed class MobileInputBridge : MonoBehaviour
    {
        [SerializeField] private PlayerMotor motor;
        [SerializeField] private OrbitCamera orbitCamera;
        [SerializeField] private WeaponController weapon;
        private Vector2 move;
        public void SetMove(Vector2 value) { move = Vector2.ClampMagnitude(value, 1f); if (motor) motor.SetMove(move); }
        public void AddLookDelta(Vector2 value) { if (orbitCamera) orbitCamera.SetLookDelta(value); }
        public void SetSprint(bool value) { if (motor) motor.SetSprint(value); }
        public void SetCrouch(bool value) { if (motor) motor.SetCrouch(value); }
        public void SetProne(bool value) { if (motor) motor.SetProne(value); }
        public void Jump() { if (motor) motor.QueueJump(); }
        public void Fire() { if (weapon) weapon.TryFire(); }
        public void Reload() { if (weapon) weapon.Reload(); }
        public void SetAim(bool value) { if (orbitCamera) orbitCamera.SetFirstPerson(value); }
        public void PlayUiClick() { AudioManager.Instance?.PlayUiClick(); }
    }
}
