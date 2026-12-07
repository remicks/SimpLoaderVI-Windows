// SPDX-License-Identifier: GPL-3.0-only
using System.Windows;

namespace SimpLoaderVI;

public partial class MainWindow
{
    private const string ViceXDownloadPage = "https://git.gtahub.st/Draco/ViceX-darner/releases";
    private void ViceXPage_Click(object sender, RoutedEventArgs e) => OpenSite(ViceXDownloadPage);
}
