using UnityEngine;

public class SimulationUI : MonoBehaviour
{
    public bool showControls = true;

    private GUIStyle panelStyle;
    private GUIStyle titleStyle;
    private GUIStyle labelStyle;
    private GUIStyle buttonStyle;
    private GUIStyle activeButtonStyle;

    private Texture2D panelTex;
    private Texture2D buttonTex;
    private Texture2D activeButtonTex;

    private void InitStyles()
    {
        if (panelStyle != null)
        {
            return;
        }

        panelTex = MakeTex(new Color(0.06f, 0.08f, 0.12f, 0.86f));
        buttonTex = MakeTex(new Color(0.16f, 0.20f, 0.28f, 0.95f));
        activeButtonTex = MakeTex(new Color(0.28f, 0.45f, 0.85f, 0.95f));

        panelStyle = new GUIStyle(GUI.skin.box)
        {
            normal = { background = panelTex },
            padding = new RectOffset(14, 14, 12, 12)
        };

        titleStyle = new GUIStyle(GUI.skin.label)
        {
            fontSize = 15,
            fontStyle = FontStyle.Bold,
            wordWrap = false,
            normal = { textColor = Color.white }
        };

        labelStyle = new GUIStyle(GUI.skin.label)
        {
            fontSize = 14,
            wordWrap = false,
            normal = { textColor = new Color(0.9f, 0.92f, 0.96f) }
        };

        buttonStyle = new GUIStyle(GUI.skin.button)
        {
            fontSize = 13,
            fontStyle = FontStyle.Bold,
            normal = { background = buttonTex, textColor = Color.white },
            hover = { background = activeButtonTex, textColor = Color.white },
            active = { background = activeButtonTex, textColor = Color.white }
        };

        activeButtonStyle = new GUIStyle(buttonStyle)
        {
            normal = { background = activeButtonTex, textColor = Color.white }
        };
    }

    private void OnGUI()
    {
        SimulationManager sim = SimulationManager.Instance;
        if (sim == null)
        {
            return;
        }

        InitStyles();

        float scale = Mathf.Max(0.75f, Screen.height / 900f);
        Matrix4x4 prevMatrix = GUI.matrix;
        GUI.matrix = Matrix4x4.TRS(Vector3.zero, Quaternion.identity, new Vector3(scale, scale, 1f));

        DrawStatsPanel(sim);
        DrawControlsPanel(sim, scale);

        GUI.matrix = prevMatrix;
    }

    private void DrawStatsPanel(SimulationManager sim)
    {
        GUILayout.BeginArea(new Rect(18, 18, 260, 145), panelStyle);
        GUILayout.Label("ESTADO DE EVACUACIÓN", titleStyle);
        GUILayout.Space(8);

        DrawColoredStat("Civiles escapados:", sim.EscapedCount, new Color(0.45f, 1f, 0.40f));
        DrawColoredStat("Civiles asesinados:", sim.CapturedCount, new Color(1f, 0.35f, 0.25f));
        DrawColoredStat("Criminales detenidos:", sim.ArrestedCount, new Color(0.45f, 0.55f, 1f));

        GUILayout.EndArea();
    }

    private void DrawColoredStat(string label, int value, Color valueColor)
    {
        GUILayout.BeginHorizontal();
        GUILayout.Label(label, labelStyle, GUILayout.Width(175));
        Color prev = GUI.color;
        GUI.color = valueColor;
        GUILayout.Label(value.ToString(), titleStyle);
        GUI.color = prev;
        GUILayout.EndHorizontal();
    }

    private void DrawControlsPanel(SimulationManager sim, float scale)
    {
        float virtualWidth = Screen.width / scale;
        float panelW = 290f;
        float panelX = virtualWidth - panelW - 18f;

        if (!showControls)
        {
            if (GUI.Button(new Rect(virtualWidth - 138f, 18f, 120f, 30f), "Mostrar Panel", buttonStyle))
            {
                showControls = true;
            }
            return;
        }

        GUILayout.BeginArea(new Rect(panelX, 18, panelW, 310), panelStyle);

        GUILayout.BeginHorizontal();
        GUILayout.Label("CONFIGURACIÓN", titleStyle);
        GUILayout.FlexibleSpace();
        if (GUILayout.Button("Ocultar", buttonStyle, GUILayout.Width(68), GUILayout.Height(24)))
        {
            showControls = false;
        }
        GUILayout.EndHorizontal();

        GUILayout.Space(8);
        GUILayout.Label("Escenario:", labelStyle);
        GUILayout.BeginHorizontal();
        string[] levelNames = { "1: Columnas", "2: Cobertura", "3: Dinámico" };
        for (int i = 0; i < levelNames.Length; i++)
        {
            GUIStyle st = sim.currentLevelIndex == i ? activeButtonStyle : buttonStyle;
            if (GUILayout.Button(levelNames[i], st, GUILayout.Height(28)))
            {
                sim.SelectLevel(i);
            }
        }
        GUILayout.EndHorizontal();

        GUILayout.Space(10);
        sim.civilianCount = DrawCounterRow("Civiles", sim.civilianCount, 0, 30);
        sim.criminalCount = DrawCounterRow("Criminales", sim.criminalCount, 0, 15);
        sim.policeCount = DrawCounterRow("Policías", sim.policeCount, 0, 15);

        GUILayout.Space(12);
        if (GUILayout.Button("Reiniciar Nivel", activeButtonStyle, GUILayout.Height(34)))
        {
            sim.RestartSimulation();
        }

        GUILayout.EndArea();
    }

    private int DrawCounterRow(string label, int value, int min, int max)
    {
        GUILayout.BeginHorizontal();
        GUILayout.Label(label, labelStyle, GUILayout.Width(110));

        if (GUILayout.Button("-", buttonStyle, GUILayout.Width(32), GUILayout.Height(24)))
        {
            value = Mathf.Max(min, value - 1);
        }

        GUILayout.Label(value.ToString(), titleStyle, GUILayout.Width(36));

        if (GUILayout.Button("+", buttonStyle, GUILayout.Width(32), GUILayout.Height(24)))
        {
            value = Mathf.Min(max, value + 1);
        }

        GUILayout.EndHorizontal();
        GUILayout.Space(4);
        return value;
    }

    private Texture2D MakeTex(Color color)
    {
        Texture2D tex = new Texture2D(1, 1);
        tex.SetPixel(0, 0, color);
        tex.Apply();
        return tex;
    }
}
