#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.UIElements;
using UnityEngine.UIElements;

namespace oldcbk.FolderPathUIUtils
{
	public class FolderField: BindableElement, INotifyValueChanged<string>
	{
		// UI
		readonly ObjectField m_objField;
		readonly HelpBox m_helpBox;

		// data
		string m_folderPath;

		public string value
		{
			get => m_folderPath;
			set
			{
				if (m_folderPath == value) return;
				var previous = m_folderPath;
				SetValueWithoutNotify(value);
				if (panel != null)
				{
					using var evt = ChangeEvent<string>.GetPooled(previous, m_folderPath);
					evt.target = this;
					SendEvent(evt);
				}
			}
		}

		public new class UxmlFactory: UxmlFactory<FolderField, UxmlTraits> { }
		public FolderField()
		{
			style.flexDirection = FlexDirection.Column;
			m_objField = new ObjectField()
			{
				objectType = typeof(DefaultAsset),
				allowSceneObjects = false,
			};
			m_objField.RegisterValueChangedCallback(evt =>
			{
				value = AssetDatabase.GetAssetPath(evt.newValue);
			});
			m_helpBox = new("选1个文件夹", HelpBoxMessageType.Warning)
			{
				style = {
					//minHeight = 20,
					display = DisplayStyle.None
				}
			};
			Add(m_objField);
			Add(m_helpBox);
		}
		public void SetValueWithoutNotify(string newValue)
		{
			if (!string.IsNullOrEmpty(newValue) && AssetDatabase.IsValidFolder(newValue))
			{
				m_folderPath = newValue;
				var obj = AssetDatabase.LoadAssetAtPath<DefaultAsset>(newValue);
				m_objField.SetValueWithoutNotify(obj);
				m_helpBox.style.display = DisplayStyle.None;
			}
			else
			{
				m_folderPath = string.Empty;
				m_objField.SetValueWithoutNotify(null);
				m_helpBox.style.display = DisplayStyle.Flex;
			}
		}
	}
}
#endif
