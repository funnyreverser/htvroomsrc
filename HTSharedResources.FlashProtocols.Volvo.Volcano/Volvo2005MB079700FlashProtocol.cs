using System.Collections.Generic;
using HT.CC;
using HTSharedResources.CommTools.J2534;
using HTSharedResources.DTCs;

namespace HTSharedResources.FlashProtocols.Volvo.Volcano;

public class Volvo2005MB079700FlashProtocol : Volvo2004MB079700FlashProtocol
{
	private readonly List<ModuleContainer> list_2 = new List<ModuleContainer>
	{
		new ModuleContainer
		{
			ModuleID = 1u,
			ModuleName = "Brake Control Module",
			ModuleIsOnHighSpeedBus = true
		},
		new ModuleContainer
		{
			ModuleID = 26u,
			ModuleName = "Differential Electronic Module",
			ModuleIsOnHighSpeedBus = true
		},
		new ModuleContainer
		{
			ModuleID = 32u,
			ModuleName = "Suspension Module",
			ModuleIsOnHighSpeedBus = true
		},
		new ModuleContainer
		{
			ModuleID = 40u,
			ModuleName = "Steering Angle Sensor",
			ModuleIsOnHighSpeedBus = true
		},
		new ModuleContainer
		{
			ModuleID = 73u,
			ModuleName = "Steering Wheel Module",
			ModuleIsOnHighSpeedBus = true
		},
		new ModuleContainer
		{
			ModuleID = 80u,
			ModuleName = "Central Electronic Module",
			ModuleIsOnHighSpeedBus = true
		},
		new ModuleContainer
		{
			ModuleID = 110u,
			ModuleName = "Transmission Control Module",
			ModuleIsOnHighSpeedBus = true
		},
		new ModuleContainer
		{
			ModuleID = 112u,
			ModuleName = "Headlight Control Module",
			ModuleIsOnHighSpeedBus = true
		},
		new ModuleContainer
		{
			ModuleID = 122u,
			ModuleName = "Engine Control Module",
			ModuleIsOnHighSpeedBus = true
		},
		new ModuleContainer
		{
			ModuleID = 81u,
			ModuleName = "Driver Information Module",
			ModuleIsOnHighSpeedBus = false
		},
		new ModuleContainer
		{
			ModuleID = 88u,
			ModuleName = "SRS Airbag Module",
			ModuleIsOnHighSpeedBus = false
		}
	};

	public Volvo2005MB079700FlashProtocol(UserLicense userLicense_0)
		: base(userLicense_0)
	{
	}

	public override BAUD_RATE vmethod_0()
	{
		return BAUD_RATE.CAN_500000;
	}

	protected override double FlashTime()
	{
		return 90.0;
	}

	public override J2534Device GetMinimumDeviceRequirements()
	{
		return new J2534Device
		{
			CANChannels = 2,
			RequireDiCEFunctionality = true
		};
	}

	public override bool Connect(bool slowTransmitMode = false)
	{
		SetSlowTransmitMode(slowTransmitMode);
		return this.Connect2005P2();
	}

	protected override void vmethod_2()
	{
		this.Connect2005P2DENSOSWDL();
	}

	protected override List<ModuleContainer> ModuleList()
	{
		return list_2;
	}
}
