using UnityEngine;

public interface IVisible
{
    bool IsCivilian();
    bool IsCriminal();
    bool IsPolice();
    Transform GetTransform();
    Vector3 GetVelocity();
}
