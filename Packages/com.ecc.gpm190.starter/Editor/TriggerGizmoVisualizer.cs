using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace ECC.GPM190.Starter.Editor
{
    /// <summary>
    /// Draws puzzle links in the Scene view: cyan from trigger zones, yellow from switches to the doors they open.
    /// Targets set in a trigger's or switch's events and Gizmo Targets list are included.
    /// </summary>
    public static class TriggerGizmoVisualizer
    {
        private const float LineWidth = 5f;

        public static List<GameObject> LinkedObjects(TriggerZoneEvent trigger)
        {
            var serialized = new SerializedObject(trigger);
            return Collect(trigger.GizmoTargets, serialized, "onEnter", "onExit", "onStay");
        }

        public static List<GameObject> LinkedObjects(InteractableSwitch puzzleSwitch)
        {
            return Collect(puzzleSwitch.GizmoTargets, new SerializedObject(puzzleSwitch), "onStateChanged");
        }

        public static List<GameObject> LinkedObjects(GatedDoor door)
        {
            var linked = new List<GameObject>();
            foreach (var puzzleSwitch in door.Switches)
            {
                Add(linked, puzzleSwitch);
            }

            return linked;
        }

        [DrawGizmo(GizmoType.Selected | GizmoType.NonSelected)]
        private static void DrawTrigger(TriggerZoneEvent trigger, GizmoType gizmoType)
        {
            DrawVolume(trigger, Color.cyan);
            foreach (var target in LinkedObjects(trigger))
            {
                DrawLink(Centre(trigger.gameObject), Centre(target), Color.cyan);
            }
        }

        [DrawGizmo(GizmoType.Selected | GizmoType.NonSelected)]
        private static void DrawSwitch(InteractableSwitch puzzleSwitch, GizmoType gizmoType)
        {
            DrawVolume(puzzleSwitch, Color.yellow);
            foreach (var target in LinkedObjects(puzzleSwitch))
            {
                DrawLink(Centre(puzzleSwitch.gameObject), Centre(target), Color.yellow);
            }
        }

        [DrawGizmo(GizmoType.Selected | GizmoType.NonSelected)]
        private static void DrawDoor(GatedDoor door, GizmoType gizmoType)
        {
            foreach (var puzzleSwitch in LinkedObjects(door))
            {
                DrawLink(Centre(puzzleSwitch), Centre(door.gameObject), Color.yellow);
            }
        }

        private static List<GameObject> Collect(IReadOnlyList<GameObject> listed, SerializedObject source, params string[] events)
        {
            var linked = new List<GameObject>();
            if (listed != null)
            {
                foreach (var target in listed)
                {
                    Add(linked, target);
                }
            }

            foreach (var eventName in events)
            {
                var calls = source.FindProperty(eventName + ".m_PersistentCalls.m_Calls");
                for (var index = 0; calls != null && index < calls.arraySize; index++)
                {
                    Add(linked, calls.GetArrayElementAtIndex(index).FindPropertyRelative("m_Target").objectReferenceValue);
                }
            }

            return linked;
        }

        private static void Add(List<GameObject> linked, Object target)
        {
            var found = target is Component component && component != null ? component.gameObject : target as GameObject;

            // Objects with nothing to see, such as a reset controller, would draw a line to empty space.
            if (found != null && !linked.Contains(found) && found.GetComponentInChildren<Renderer>() != null)
            {
                linked.Add(found);
            }
        }

        private static Vector3 Centre(GameObject target)
        {
            var renderer = target.GetComponentInChildren<Renderer>();
            return renderer == null ? target.transform.position : renderer.bounds.center;
        }

        private static void DrawVolume(Component source, Color color)
        {
            var volume = source.GetComponent<Collider>();
            var volume2D = source.GetComponent<Collider2D>();
            if (volume == null && volume2D == null)
            {
                return;
            }

            var bounds = volume != null ? volume.bounds : volume2D.bounds;
            Gizmos.color = color;
            Gizmos.DrawWireCube(bounds.center, bounds.size);
        }

        private static void DrawLink(Vector3 from, Vector3 to, Color color)
        {
            var direction = to - from;
            if (direction.sqrMagnitude < 0.01f)
            {
                return;
            }

            var previous = Handles.color;
            Handles.color = color;
            Handles.zTest = UnityEngine.Rendering.CompareFunction.Always;
            Handles.DrawAAPolyLine(LineWidth, from, to);
            var middle = from + direction * 0.5f;
            Handles.ConeHandleCap(0, middle, Quaternion.LookRotation(direction), HandleUtility.GetHandleSize(middle) * 0.2f, EventType.Repaint);
            Handles.color = previous;
        }
    }
}
