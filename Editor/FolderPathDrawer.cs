#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.UIElements;
using UnityEngine.UIElements;

namespace oldcbk.FolderPathUIUtils
{
	[CustomPropertyDrawer(typeof(FolderPathAttribute))]
	public class FolderPathDrawer: PropertyDrawer
	{
		public override VisualElement CreatePropertyGUI(SerializedProperty property)
		{
			VisualElement root = new();
			if (property.propertyType != SerializedPropertyType.String)
			{
				root.Add(new IMGUIContainer(() =>
				{
					EditorGUILayout.HelpBox(
						$"{property.serializedObject.targetObject.GetType()}\n" +
						$"{property.name}:\n" +
						$"[FolderPath]只能用于string字段", MessageType.Warning);
				}));
				return root;
			}
			FolderField folderField = new();
			folderField.BindProperty(property);
			root.Add(folderField);
			return root;
		}
	}
}
#endif
