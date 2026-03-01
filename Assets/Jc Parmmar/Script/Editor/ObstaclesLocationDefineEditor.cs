using System.Linq;
using UnityEditor;
using UnityEngine;


[CustomEditor(typeof(GridDetails))]//Define Which script we should Edit
public class ObstaclesLocationDefineEditor : Editor
{
    /// <summary>
    /// Override OnInspectorGUI method call when particular script will be open in inspector
    /// </summary>
    public override void OnInspectorGUI()
    {
        var data = (GridDetails)target;//Get the specific script details

        //Create input field to enter data
        data.rows = EditorGUILayout.IntField("Rows", data.rows);
        data.columns = EditorGUILayout.IntField("Columns", data.columns);

        //Add space and label for Grid
        EditorGUILayout.Space();
        EditorGUILayout.LabelField("Obstacle Grid", EditorStyles.boldLabel);

        //Run Through of every row
        for (int r = 0; r < data.rows; r++)
        {
            //create horizontal space for toggle
            EditorGUILayout.BeginHorizontal();
            //run Through of every coloum
            for (int c = 0; c < data.columns; c++)
            {
                //create toggle to represent that specific cell
                bool isObstacle = data.obstacleCells.Any(cell => cell.row == r && cell.col == c);
                bool toggled = EditorGUILayout.Toggle(isObstacle, GUILayout.Width(20));

                if (toggled && !isObstacle)
                {
                    data.obstacleCells.Add(new Cell(r, c));
                    EditorUtility.SetDirty(data);
                }
                else if (!toggled && isObstacle)
                {
                    data.obstacleCells.RemoveAll(cell => cell.row == r && cell.col == c);
                    EditorUtility.SetDirty(data);
                }
            }
            //after creating one row close the horizontal space
            EditorGUILayout.EndHorizontal();
        }

        //Confirm that data is changed!!!
        if (GUI.changed)
        {
            SerializedObject obj = new SerializedObject(data);
            obj.ApplyModifiedProperties();
        }
    }
}