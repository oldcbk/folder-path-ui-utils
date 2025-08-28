#if UNITY_EDITOR
using System;
using UnityEditor;
using UnityEditor.UIElements;
using UnityEngine;
using UnityEngine.Assertions;
using UnityEngine.UIElements;

namespace oldcbk.FolderPathUIUtils
{
	[Serializable]
	public class FolderPath
	{
		public event Action<string> pathChanged;

		[SerializeField]
		string m_folderPath = string.Empty;

		private void Invoke()
		{
			pathChanged?.Invoke(m_folderPath);
		}

		[CustomPropertyDrawer(typeof(FolderPath))]
		public class Drawer: PropertyDrawer
		{
			public override VisualElement CreatePropertyGUI(SerializedProperty property)
			{
				FolderField folderField = new();
				folderField.BindProperty(property.FindPropertyRelative("m_folderPath"));
				folderField.RegisterValueChangedCallback(_ =>
				{
					var folderPath = fieldInfo.GetValue(property.serializedObject.targetObject) as FolderPath;
					Assert.IsNotNull(folderPath);
					folderPath.Invoke();
				});
				return folderField;
			}
		}
	}
}
#endif