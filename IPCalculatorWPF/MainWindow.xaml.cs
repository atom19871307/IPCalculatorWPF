using System;
using System.Net;
using System.Windows;

namespace IPCalculatorWPF
{
	public partial class MainWindow : Window
	{
		public MainWindow()
		{
			InitializeComponent();
		}

		// «Расчитать» կոճակի սեղմման իրադարձությունը
		private void BtnCalculate_Click(object sender, RoutedEventArgs e)
		{
			string ipInput = TxtIP.Text.Trim();
			string maskInput = TxtMask.Text.Trim();

			try
			{
				IPAddress ip = IPAddress.Parse(ipInput);
				IPAddress mask = IPAddress.Parse(maskInput);

				byte[] ipBytes = ip.GetAddressBytes();
				byte[] maskBytes = mask.GetAddressBytes();

				byte[] networkBytes = new byte[4];
				byte[] broadcastBytes = new byte[4];
				int zeroBitsCount = 0;

				for (int i = 0; i < 4; i++)
				{
					networkBytes[i] = (byte)(ipBytes[i] & maskBytes[i]);
					broadcastBytes[i] = (byte)(ipBytes[i] | (~maskBytes[i]));

					byte maskByte = maskBytes[i];
					for (int b = 0; b < 8; b++)
					{
						if (((maskByte >> b) & 1) == 0)
						{
							zeroBitsCount++;
						}
					}
				}

				IPAddress networkAddress = new IPAddress(networkBytes);
				IPAddress broadcastAddress = new IPAddress(broadcastBytes);

				double totalAddresses = Math.Pow(2, zeroBitsCount);
				double maxHosts = totalAddresses >= 2 ? totalAddresses - 2 : 0;

				// Արդյունքները տեղադրում ենք համապատասխան դաշտերում
				ResultNetwork.Text = networkAddress.ToString();
				ResultBroadcast.Text = broadcastAddress.ToString();
				ResultTotal.Text = totalAddresses.ToString();
				ResultHosts.Text = maxHosts.ToString();
			}
			catch (Exception)
			{
				MessageBox.Show("Ошибка: Неверный формат IP-адреса или маски!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
			}
		}

		// «Очистить» կոճակի սեղմման իրադարձությունը
		private void BtnClear_Click(object sender, RoutedEventArgs e)
		{
			TxtIP.Clear();
			TxtMask.Clear();
			ResultNetwork.Clear();
			ResultBroadcast.Clear();
			ResultTotal.Clear();
			ResultHosts.Clear();
		}

		private void ResultNetwork_TextChanged(object sender, System.Windows.Controls.TextChangedEventArgs e)
		{

		}
	}
}