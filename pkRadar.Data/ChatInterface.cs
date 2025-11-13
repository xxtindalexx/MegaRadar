using System;
using System.Runtime.InteropServices;
using Decal.Adapter;

namespace MegaRadar.Data;

public static class ChatInterface
{
	[DllImport("Decal.dll")]
	private static extern int DispatchOnChatCommand(ref IntPtr str, [MarshalAs(UnmanagedType.U4)] int target);

	private static bool Decal_DispatchOnChatCommand(string cmd)
	{
		IntPtr str = Marshal.StringToBSTR(cmd);
		try
		{
			return (DispatchOnChatCommand(ref str, 1) & 1) > 0;
		}
		finally
		{
			Marshal.FreeBSTR(str);
		}
	}

	public static void InvokeChatParser(string cmd)
	{
		if (!Decal_DispatchOnChatCommand(cmd))
		{
			CoreManager.Current.Actions.InvokeChatParser(cmd);
		}
	}
}
