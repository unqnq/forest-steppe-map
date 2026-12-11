using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// Прибирає з Input System віртуальні джойстики (vJoy тощо).
/// Навіщо: UForce вважає будь-який Joystick радіопультом і тоді повністю ігнорує клавіатуру й геймпад.
/// vJoy постійно видає газ вгорі та ввімкнений Payload Arm, тому ARM заблокований.
/// Справжній пульт (TX12 тощо) цей скрипт не чіпає.
/// </summary>
public static class IgnoreVirtualJoysticks
{
    static readonly string[] Ignored = { "vJoy" };

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    static void Init()
    {
        InputSystem.onDeviceChange -= OnDeviceChange;
        InputSystem.onDeviceChange += OnDeviceChange;

        var devices = InputSystem.devices;
        for (int i = devices.Count - 1; i >= 0; i--)
            TryRemove(devices[i]);
    }

    static void OnDeviceChange(InputDevice device, InputDeviceChange change)
    {
        if (change != InputDeviceChange.Added && change != InputDeviceChange.Reconnected) return;
        if (!(device is Joystick)) return;
        // Видаляємо не всередині сповіщення, а після найближчого оновлення вводу
        void Deferred()
        {
            InputSystem.onAfterUpdate -= Deferred;
            TryRemove(device);
        }
        InputSystem.onAfterUpdate += Deferred;
    }

    static void TryRemove(InputDevice device)
    {
        if (!(device is Joystick) || !device.added) return;
        string name = device.displayName + " " + device.description.product + " " + device.description.manufacturer;
        foreach (var n in Ignored)
        {
            if (name.IndexOf(n, System.StringComparison.OrdinalIgnoreCase) < 0) continue;
            Debug.Log($"[IgnoreVirtualJoysticks] Прибрала віртуальний джойстик: {device.displayName}");
            InputSystem.RemoveDevice(device);
            return;
        }
    }
}
