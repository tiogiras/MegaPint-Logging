#if UNITY_EDITOR
using System.IO;
using UnityEditor;
using UnityEngine;
using UnityEngine.UIElements;

namespace MegaPint.Editor.Scripts.Internal
{
[CustomEditor(typeof(Logging))]
public class LoggingInspector : UnityEditor.Editor
{
    public override VisualElement CreateInspectorGUI()
    {
        const int margin = 5;

        var root = new VisualElement
        {
            style =
            {
                marginBottom = margin,
                marginLeft = margin,
                marginRight = margin,
                marginTop = margin,
            },
        };

        var pathHeader = new TextElement
        {
            text = "Logging Output",
            style =
            {
                fontSize = 16,
                marginBottom = 10,
            },
        };
        root.Add(pathHeader);

        var pathTitle = new TextElement
        {
            text = "Output Directory",
        };
        root.Add(pathTitle);

        var pathHolder = new VisualElement
        {
            style =
            {
                flexDirection = FlexDirection.Row,
            },
        };
        root.Add(pathHolder);

        var logDataPath = Logging.ReadPath();

        var path = new TextElement
        {
            text = logDataPath,
            tooltip = logDataPath,
            style =
            {
                flexGrow = 1,
                color = Color.gray,
                textOverflow = TextOverflow.Ellipsis,
                whiteSpace = WhiteSpace.NoWrap,
                overflow = Overflow.Hidden,
            },
        };
        pathHolder.Add(path);

        var pathButton = new Button(() =>
        {
            EditorUtility.OpenFolderPanel("Select new Output Directory", logDataPath, "Logging Data");
        })
        {
            text = "Change",
        };
        pathHolder.Add(pathButton);

        var openButton = new Button(() =>
        {
            EditorUtility.RevealInFinder(Path.Combine(logDataPath, ""));
        })
        {
            text = "Open",
        };
        pathHolder.Add(openButton);

        var pathInfo = new TextElement
        {
            text =
                "The Output Directory defines where the Log files are stored.\nEach Log file will be named based on the current timestamp.",
            style =
            {
                marginTop = 5,
            },
        };

        root.Add(pathInfo);

        return root;
    }
}
}
#endif
