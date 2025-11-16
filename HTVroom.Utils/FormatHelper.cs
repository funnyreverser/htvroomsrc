using System.Collections.Generic;
using System.Windows.Forms;
using HT.CC;

namespace HTVroom.Utils;

public static class FormatHelper
{
	public static ListView.ListViewItemCollection FormatListView(ListView listView_0, List<Tune> list_0)
	{
		ListView.ListViewItemCollection listViewItemCollection = new ListView.ListViewItemCollection(listView_0);
		foreach (Tune item in list_0)
		{
			ListViewItem listViewItem = new ListViewItem(item.TuneName);
			listViewItem.SubItems.Add(item.TuneDescription);
			listViewItemCollection.Add(listViewItem);
		}
		return listViewItemCollection;
	}
}
