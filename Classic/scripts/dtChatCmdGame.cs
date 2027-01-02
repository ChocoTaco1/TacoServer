//----------------------------------DarkTiger's Chat Commands----------------------------------

// To install and use put the following  if statement at the top of chatMessageAll
// if your useing evo the override is in evoPackage.cs otherwise messages.cs

package dtChatCmd
{

function chatMessageAll(%sender, %msgString, %a1, %a2, %a3, %a4, %a5, %a6, %a7, %a8, %a9, %a10)
{
	if ( getsubstr(detag(%a2),0,1) $= "/" )
	{
        chatCmd(%sender,%a2,0);
        return;
    }

	parent::chatMessageAll(%sender, %msgString, %a1, %a2, %a3, %a4, %a5, %a6, %a7, %a8, %a9, %a10);
}

};

// Prevent package from being activated if it is already
if (!isActivePackage(dtChatCmd))
    activatePackage(dtChatCmd);

/////////////////////////////////////////////////////////////////////////////

function chatCmd(%client, %message) //%client is sender
{
	%command = strlwr(trim(getWord(%message, 0)));// strip command trim and make it lower case

	switch$(%command)
	{
      case "/help":
         if(%client.isSuperAdmin)
		 {
            messageClient(%client, 'msgChatCmd', '\c2/summon "player name" - will summon a player to you.');
            messageClient(%client, 'msgChatCmd', '\c2/warpto "player name" - will warp you to a player.');
            messageClient(%client, 'msgChatCmd', '\c2/snowsky - changes the sky to a snow sky.');
			messageClient(%client, 'msgChatCmd', '\c2/firesky - changes the sky to a fire sky.');
            messageClient(%client, 'msgChatCmd', '\c2/rainsky - changes the sky to a rain sky.');
            messageClient(%client, 'msgChatCmd', '\c2/sandsky - changes the sky to a sand sky.');
            messageClient(%client, 'msgChatCmd', '\c2/nicesky - changes the sky to a variation of four nice skies.');
            messageClient(%client, 'msgChatCmd', '\c2/normalsky - restores the original sky and weather of the map.');
			messageClient(%client, 'msgChatCmd', '\c2/spookysky - changes the sky to a halloween sky.');
            messageClient(%client, 'msgChatCmd', '\c2/fireworks - look at some fireworks.');
            messageClient(%client, 'msgChatCmd', '\c2/disableAI  -  as it sounds.');
            messageClient(%client, 'msgChatCmd', '\c2/enableAI  -  as it sounds.');
         }
         else if(%client.isAdmin)
		 {
            messageClient(%client, 'msgChatCmd', '\c2/snowsky - changes the sky to a snow sky.');
			messageClient(%client, 'msgChatCmd', '\c2/firesky - changes the sky to a fire sky.');
            messageClient(%client, 'msgChatCmd', '\c2/rainsky - changes the sky to a rain sky.');
            messageClient(%client, 'msgChatCmd', '\c2/sandsky - changes the sky to a sand sky.');
	        messageClient(%client, 'msgChatCmd', '\c2/nicesky - changes the sky to a variation of four nice skies.');
            messageClient(%client, 'msgChatCmd', '\c2/normalsky - restores the original sky and weather of the map.');
			messageClient(%client, 'msgChatCmd', '\c2/spookysky - changes the sky to a halloween sky.');
            messageClient(%client, 'msgChatCmd', '\c2/fireworks - look at some fireworks.');
			messageClient(%client, 'msgChatCmd', '\c2/aichat - to enable tor disable ai chat.');
            messageClient(%client, 'msgChatCmd', '\c2/idInfo - get id resources.');
         }
         messageClient(%client, 'msgChatCmd', '\c2/report "message" - report a problem for server owner.');
         messageClient(%client, 'msgChatCmd', '\c2/msg "message" - leave the server owner a message.');
		case "/tag" or "/pretag":
			nameTagChange(%client, getWords(%message, 1), false);
		case "/tagp" or "/posttag":
			nameTagChange(%client, getWords(%message, 1), true);
		case "/cleartag":
			nameTagChange(%client, "", false);
	   case "/summon":
         if(%client.isSuperAdmin)
		 {
			%pos = VectorAdd(%client.player.getPosition(), "0 0 10");
			%cl = clientNameAuto(getWord(%message, 1));
			%obj = %cl.player;
			%obj.setTransform(%pos SPC getWords(%obj.getTransform(), 3, 6));
			%obj.setVelocity("0 0 1");// stop them incase they are going over 9000
         }

	   case "/warpto":
         if(%client.isSuperAdmin)
		 {
			%cl = clientNameAuto(getWord(%message, 1));
			%pos = VectorAdd(%cl.player.getPosition(), "0 0 10");
			%obj = %client.player;
			%obj.setTransform(%pos SPC getWords(%obj.getTransform(), 3, 6));
         }

	   case "/fireworks":
         if(%client.isAdmin || %client.isSuperAdmin )
		 {
			fireworksSky(1);// only one sky for right now
			$CurrentSky = "fireworks";
         }

	   case "/normalsky":
         if(%client.isAdmin || %client.isSuperAdmin )
		 {
			normalSky(1);// only one sky for right now
			$CurrentSky = "normal";
         }

       case "/firesky":
         if(%client.isAdmin || %client.isSuperAdmin )
		 {
            fireSky(1);// only one sky for right now
			$CurrentSky = "fire";
         }

	   case "/rainsky":
         if(%client.isAdmin || %client.isSuperAdmin )
		 {
			rainSky(1);// only one sky for right now
			$CurrentSky = "rain";
         }

	   case "/snowsky":
         if(%client.isAdmin || %client.isSuperAdmin )
		 {
			snowSky(1);// only one sky for right now
			$CurrentSky = "snow";
         }

	   case "/sandsky":
         if(%client.isAdmin || %client.isSuperAdmin )
		 {
			sandSky(1);// only one sky for right now
			$CurrentSky = "sand";
         }
	   case "/nicesky":
         if(%client.isAdmin || %client.isSuperAdmin )
		 {
			niceSky(1);// only one sky for right now
			$CurrentSky = "nice";
		 }

	   case "/report":
		   LogMessage(%client, %message, "report");
		   messageClient(%client, 'msgChatCmd', 'Your report has been received.');

       case "/msg":
		   LogMessage(%client, %message, "message");
		   messageClient(%client, 'msgChatCmd', 'Your message has been received.');

       case "/idInfo":
			if(%client.isSuperAdmin || %client.isAdmin)
			{
				%num = new scriptObject();
				messageClient(%client, 'msgChatCmd', '\c2 Num of id left %1 / 2147483647 = %2%',%num, (%num / 2147483647) * 100);
				%num.delete();
			}

       case "/enableAI":
			if(%client.isSuperAdmin)
			{
				AISystemEnabled(true);
				messageAll('message', 'AI is now enabled.');
			}

       case "/disableAI":
			if(%client.isSuperAdmin)
			{
				AISystemEnabled(false);
				messageAll('message', 'AI is now disabled.');
			}

      case "/aichat":
         if(%client.isSuperAdmin || %client.isAdmin){
            if(!$AIDisableChat){
               $AIDisableChat = 1;
               messageAll('message', '\c2AI Chat Disable');
            }
            else{
               $AIDisableChat = 0;
               messageAll('message', '\c2AI Chat Enable');
            }
         }

	   case "/spookysky":
         if(%client.isAdmin || %client.isSuperAdmin )
		 {
			spookySky(1);// only one sky for right now
			$CurrentSky = "spookySky";
         }
		 case "/forcequit" or "/kill" or "/quit":
			if(%client.isSuperAdmin){
				if(!$CmdKillConfirm)
				{
					messageClient(%client, 'msgChatCmd', '\c2Are you sure you want to quit the server?');
					adminLog(%client, " has used quit server command. Confirm?" SPC %client.nameBase @ "(" @ %client.guid @ ").");
					$CmdKillConfirm = 1;
				}
				else
				{
					adminLog(%client, " has quit the server. Dead." SPC %client.nameBase @ "(" @ %client.guid @ ").");
					schedule(3000,0,"quit");
				}
         }
	    default:
		   messageClient(%client, 'msgChatCmd', '\c2Oops, that command is not recognized. ');
	}

}

function clientNameAuto(%name)  //client name auto complate
{
	for (%i = 0; %i < ClientGroup.getCount(); %i++)
	{ // the client list
      %client = ClientGroup.getObject(%i);
		%fullName = %client.nameBase;
		%fullName = strlwr(%fullName);
		%partname = strlwr(%name);
		for(%a=1; %a <= strlen(%partname); %a++){
		   if(getSubStr(%fullName,0,%a) $= getSubStr(%partname,0,%a)){
            //echo(getSubStr(%fullName,0,%a) SPC  getSubStr(%partname,0,%a));
            if(%c[%i] > %x){
                %x =%c[%i];
			      %f = %i;
            }
            %c[%i]++;
		   }
		}
	}
	//echo(ClientGroup.getObject(%f).nameBase);
			return ClientGroup.getObject(%f);
}

function LogMessage(%client, %msg, %cat) //phantoms chatlogging
{
	%filename = "logs/" @ %cat @ "/" @ formattimestring("mm-dd-yy") @ ".txt";

	if (!IsFile(%filename))
	{
		new fileobject(Clog);
		Clog.openforwrite(%filename);
		Clog.writeline(""@%client.namebase@"["@formattimestring("hh:nn a, mm - dd - yy")@"] : "@%msg@"");
		Clog.close();
		Clog.delete();
	}
	else
	{
		new fileobject(Clog);
		Clog.openforappend(%filename);
		Clog.writeline(""@%client.namebase@"["@formattimestring("hh:nn a, mm - dd - yy")@"] : "@%msg@"");
		Clog.close();
		Clog.delete();
	}
}

// Remembers the sky the map came with. Skies made by the commands below carry
// isCmdSky, so only the map's own sky is ever saved, and a new map is picked up by itself.
function saveMapSky()
{
	if(!isObject(Sky))
	{
		// Map without a sky and nothing saved yet
		if($MapSky::visibleDistance $= "")
		{
			$MapSky::position = "0 0 0";
			$MapSky::rotation = "1 0 0 0";
			$MapSky::scale = "1 1 1";
			$MapSky::materialList = "sky_lush_blue.dml";
			$MapSky::fogColor = "0.42 0.42 0.42 1";
			$MapSky::SkySolidColor = "0.42 0.42 0.42 0";
			$MapSky::useSkyTextures = "1";
			$MapSky::visibleDistance = "450";
			$MapSky::fogDistance = "220";
			$MapSky::high_visibleDistance = "-1";
			$MapSky::high_fogDistance = "-1";
			for(%i = 1; %i <= 3; %i++)
			{
				$MapSky::fogVolume[%i] = "0 0 0";
				$MapSky::fogVolumeColor[%i] = "128 128 128 0";
				$MapSky::high_fogVolume[%i] = "-1 0 0";
			}
		}
		return;
	}
	if(Sky.isCmdSky)
		return;

	// A new map, or its own weather is back
	$MapSky::weatherCount = 0;

	// Distances and fog bands, used by every command
	$MapSky::visibleDistance = Sky.visibleDistance;
	$MapSky::fogDistance = Sky.fogDistance;
	$MapSky::high_visibleDistance = Sky.high_visibleDistance;
	$MapSky::high_fogDistance = Sky.high_fogDistance;
	$MapSky::fogVolume[1] = Sky.fogVolume1;
	$MapSky::fogVolume[2] = Sky.fogVolume2;
	$MapSky::fogVolume[3] = Sky.fogVolume3;
	$MapSky::fogVolumeColor[1] = Sky.fogVolumeColor1;
	$MapSky::fogVolumeColor[2] = Sky.fogVolumeColor2;
	$MapSky::fogVolumeColor[3] = Sky.fogVolumeColor3;
	$MapSky::high_fogVolume[1] = Sky.high_fogVolume1;
	$MapSky::high_fogVolume[2] = Sky.high_fogVolume2;
	$MapSky::high_fogVolume[3] = Sky.high_fogVolume3;

	// The rest, used by /normalsky
	$MapSky::position = Sky.position;
	$MapSky::rotation = Sky.rotation;
	$MapSky::scale = Sky.scale;
	$MapSky::materialList = Sky.materialList;
	$MapSky::fogColor = Sky.fogColor;
	$MapSky::SkySolidColor = Sky.SkySolidColor;
	$MapSky::useSkyTextures = Sky.useSkyTextures;
	$MapSky::renderBottomTexture = Sky.renderBottomTexture;
	$MapSky::windVelocity = Sky.windVelocity;
	$MapSky::windEffectPrecipitation = Sky.windEffectPrecipitation;
	$MapSky::cloudSpeed1 = Sky.cloudSpeed1;
	$MapSky::cloudSpeed2 = Sky.cloudSpeed2;
	$MapSky::cloudSpeed3 = Sky.cloudSpeed3;
	$MapSky::cloudHeightPer[0] = Sky.cloudHeightPer[0];
	$MapSky::cloudHeightPer[1] = Sky.cloudHeightPer[1];
	$MapSky::cloudHeightPer[2] = Sky.cloudHeightPer[2];
}

// Remembers one of the map's own weather objects, for /normalsky
function saveWeather(%obj)
{
	%n = $MapSky::weatherCount + 0;
	$MapSky::weatherCount++;

	%class = %obj.getClassName();
	$MapSky::weather[%n, class] = %class;
	$MapSky::weather[%n, dataBlock] = %obj.getDataBlock().getName();
	$MapSky::weather[%n, position] = %obj.position;
	$MapSky::weather[%n, rotation] = %obj.rotation;
	$MapSky::weather[%n, scale] = %obj.scale;

	switch$(%class)
	{
		case "Precipitation":
			$MapSky::weather[%n, percentage] = %obj.percentage;
			$MapSky::weather[%n, color1] = %obj.color1;
			$MapSky::weather[%n, color2] = %obj.color2;
			$MapSky::weather[%n, color3] = %obj.color3;
			$MapSky::weather[%n, offsetSpeed] = %obj.offsetSpeed;
			$MapSky::weather[%n, minVelocity] = %obj.minVelocity;
			$MapSky::weather[%n, maxVelocity] = %obj.maxVelocity;
			$MapSky::weather[%n, maxNumDrops] = %obj.maxNumDrops;
			$MapSky::weather[%n, maxRadius] = %obj.maxRadius;
		case "Lightning":
			$MapSky::weather[%n, strikesPerMinute] = %obj.strikesPerMinute;
			$MapSky::weather[%n, strikeWidth] = %obj.strikeWidth;
			$MapSky::weather[%n, chanceToHitTarget] = %obj.chanceToHitTarget;
			$MapSky::weather[%n, strikeRadius] = %obj.strikeRadius;
			$MapSky::weather[%n, boltStartRadius] = %obj.boltStartRadius;
			$MapSky::weather[%n, color] = %obj.color;
			$MapSky::weather[%n, fadeColor] = %obj.fadeColor;
			$MapSky::weather[%n, useFog] = %obj.useFog;
		case "FireballAtmosphere":
			$MapSky::weather[%n, dropRadius] = %obj.dropRadius;
			$MapSky::weather[%n, dropsPerMinute] = %obj.dropsPerMinute;
			$MapSky::weather[%n, minDropAngle] = %obj.minDropAngle;
			$MapSky::weather[%n, maxDropAngle] = %obj.maxDropAngle;
			$MapSky::weather[%n, startVelocity] = %obj.startVelocity;
			$MapSky::weather[%n, dropHeight] = %obj.dropHeight;
			$MapSky::weather[%n, dropDir] = %obj.dropDir;
	}
}

// Deletes all weather of one kind. The map's own is remembered first.
function removeWeather(%name)
{
	while(isObject(%name))
	{
		%obj = nameToID(%name);
		if(!%obj.isCmdSky)
			saveWeather(%obj);
		%obj.delete();
	}
}

// Puts back the weather the map came with
function restoreWeather()
{
	for(%n = 0; %n < $MapSky::weatherCount; %n++)
	{
		switch$($MapSky::weather[%n, class])
		{
			case "Precipitation":
				%obj = new Precipitation(Precipitation)
				{
					position = $MapSky::weather[%n, position];
					rotation = $MapSky::weather[%n, rotation];
					scale = $MapSky::weather[%n, scale];
					dataBlock = $MapSky::weather[%n, dataBlock];
					percentage = $MapSky::weather[%n, percentage];
					color1 = $MapSky::weather[%n, color1];
					color2 = $MapSky::weather[%n, color2];
					color3 = $MapSky::weather[%n, color3];
					offsetSpeed = $MapSky::weather[%n, offsetSpeed];
					minVelocity = $MapSky::weather[%n, minVelocity];
					maxVelocity = $MapSky::weather[%n, maxVelocity];
					maxNumDrops = $MapSky::weather[%n, maxNumDrops];
					maxRadius = $MapSky::weather[%n, maxRadius];
				};
			case "Lightning":
				%obj = new Lightning(Lightning)
				{
					position = $MapSky::weather[%n, position];
					rotation = $MapSky::weather[%n, rotation];
					scale = $MapSky::weather[%n, scale];
					dataBlock = $MapSky::weather[%n, dataBlock];
					strikesPerMinute = $MapSky::weather[%n, strikesPerMinute];
					strikeWidth = $MapSky::weather[%n, strikeWidth];
					chanceToHitTarget = $MapSky::weather[%n, chanceToHitTarget];
					strikeRadius = $MapSky::weather[%n, strikeRadius];
					boltStartRadius = $MapSky::weather[%n, boltStartRadius];
					color = $MapSky::weather[%n, color];
					fadeColor = $MapSky::weather[%n, fadeColor];
					useFog = $MapSky::weather[%n, useFog];
				};
			case "FireballAtmosphere":
				%obj = new FireballAtmosphere(FireballAtmosphere)
				{
					position = $MapSky::weather[%n, position];
					rotation = $MapSky::weather[%n, rotation];
					scale = $MapSky::weather[%n, scale];
					dataBlock = $MapSky::weather[%n, dataBlock];
					dropRadius = $MapSky::weather[%n, dropRadius];
					dropsPerMinute = $MapSky::weather[%n, dropsPerMinute];
					minDropAngle = $MapSky::weather[%n, minDropAngle];
					maxDropAngle = $MapSky::weather[%n, maxDropAngle];
					startVelocity = $MapSky::weather[%n, startVelocity];
					dropHeight = $MapSky::weather[%n, dropHeight];
					dropDir = $MapSky::weather[%n, dropDir];
				};
		}
		MissionCleanup.add(%obj);
	}
}

function removeSky(%sky)
{
	saveMapSky();

	if(isObject(Sky))
		Sky.delete();
	if(isObject(Precipitation))
		alxStopAll();
	removeWeather("Precipitation");
	removeWeather("Lightning");
	removeWeather("FireballAtmosphere");
	while(isObject(PlanetSoundEmitter))
		PlanetSoundEmitter.delete();
}

// Puts back the sky and weather the map came with
function normalSky(%sky)
{
	// Already the map's own sky
	if(!isObject(Sky) || !Sky.isCmdSky)
		return;

	MessageAll('Msg', "\c2Looks like the weather is clearing up.");

	removeSky(%sky);

	new Sky(Sky)
	{
		position = $MapSky::position;
		rotation = $MapSky::rotation;
		scale = $MapSky::scale;
		materialList = $MapSky::materialList;
		fogColor = $MapSky::fogColor;
		SkySolidColor = $MapSky::SkySolidColor;
		useSkyTextures = $MapSky::useSkyTextures;
		renderBottomTexture = $MapSky::renderBottomTexture;
		windVelocity = $MapSky::windVelocity;
		windEffectPrecipitation = $MapSky::windEffectPrecipitation;
		cloudSpeed1 = $MapSky::cloudSpeed1;
		cloudSpeed2 = $MapSky::cloudSpeed2;
		cloudSpeed3 = $MapSky::cloudSpeed3;
		cloudHeightPer[0] = $MapSky::cloudHeightPer[0];
		cloudHeightPer[1] = $MapSky::cloudHeightPer[1];
		cloudHeightPer[2] = $MapSky::cloudHeightPer[2];
		visibleDistance = $MapSky::visibleDistance;
		fogDistance = $MapSky::fogDistance;
		high_visibleDistance = $MapSky::high_visibleDistance;
		high_fogDistance = $MapSky::high_fogDistance;
		fogVolume1 = $MapSky::fogVolume[1];
		fogVolume2 = $MapSky::fogVolume[2];
		fogVolume3 = $MapSky::fogVolume[3];
		fogVolumeColor1 = $MapSky::fogVolumeColor[1];
		fogVolumeColor2 = $MapSky::fogVolumeColor[2];
		fogVolumeColor3 = $MapSky::fogVolumeColor[3];
		high_fogVolume1 = $MapSky::high_fogVolume[1];
		high_fogVolume2 = $MapSky::high_fogVolume[2];
		high_fogVolume3 = $MapSky::high_fogVolume[3];
	};

	MissionCleanup.add(Sky);
	restoreWeather();
}

function fireSky(%sky)
{
	if($CurrentSky $= "fire")
		return;

	MessageAll('Msg', "\c2Is it getting hot outside?");

	removeSky(%sky);

	new Sky(Sky)
	{
		position = "-1216 -1336 0";
		rotation = "1 0 0 0";
		scale = "1 1 1";
		cloudHeightPer[0] = "0.249971";
		cloudHeightPer[1] = "0.25";
		cloudHeightPer[2] = "0.05";
		cloudSpeed1 = "0.003";
		cloudSpeed2 = "0.001";
		cloudSpeed3 = "0.0008";
		useSkyTextures = "1";
		renderBottomTexture = "0";
		SkySolidColor = "0.000000 0.000000 0.000000 0.000000";
		fogColor = "0.500000 0.200000 0.000000 1.000000";
		materialList = "RedPlanet.dml";
		windVelocity = "1 0 0";
		windEffectPrecipitation = "0";

		cloudSpeed0 = "0.000000 0.000000";

		// The map's own distances and fog bands
		visibleDistance = $MapSky::visibleDistance;
		fogDistance = $MapSky::fogDistance;
		high_visibleDistance = $MapSky::high_visibleDistance;
		high_fogDistance = $MapSky::high_fogDistance;
		fogVolume1 = $MapSky::fogVolume[1];
		fogVolume2 = $MapSky::fogVolume[2];
		fogVolume3 = $MapSky::fogVolume[3];
		fogVolumeColor1 = $MapSky::fogVolumeColor[1];
		fogVolumeColor2 = $MapSky::fogVolumeColor[2];
		fogVolumeColor3 = $MapSky::fogVolumeColor[3];
		high_fogVolume1 = $MapSky::high_fogVolume[1];
		high_fogVolume2 = $MapSky::high_fogVolume[2];
		high_fogVolume3 = $MapSky::high_fogVolume[3];
		isCmdSky = "1";
	};

	MissionCleanup.add(Sky);

	%fireball = new FireballAtmosphere(FireballAtmosphere)
	{
		position = "0 0 0";
		rotation = "1 0 0 0";
		scale = "1 1 1";
		dataBlock = "fireball";
		lockCount = "1";
		homingCount = "1";
		dropRadius = 100;
		dropsPerMinute = 200;
		minDropAngle = "0";
		maxDropAngle = "50";
		startVelocity = "300";
		dropHeight = "2000";
		dropDir = "0.212 0.212 -0.953998";
		isCmdSky = "1";
	};
	%embers = new Precipitation(Precipitation)
	{
		position = "116.059 -26.7731 156.557";
		rotation = "1 0 0 0";
		scale = "1 1 1";
		dataBlock = "Snow";
		lockCount = "0";
		homingCount = "0";
		percentage = "1";
		color1 = "0.000000 0.000000 0.000000 1.000000";
		color2 = "-1.000000 0.000000 0.000000 1.000000";
		color3 = "-1.000000 0.000000 0.000000 1.000000";
		offsetSpeed = "0";
		minVelocity = "0.02";
		maxVelocity = "0.06";
		maxNumDrops = "500";
		maxRadius = "125";
		isCmdSky = "1";
	};
	%firewind =	new AudioEmitter(PlanetSoundEmitter)
	{
		position = "289.762 209.214 173.677";
		rotation = "1 0 0 0";
		scale = "1 1 1";
		fileName = "fx/environment/drywind.wav";
		useProfileDescription = "0";
		outsideAmbient = "1";
		volume = "1";
		isLooping = "1";
		is3D = "0";
		minDistance = "20";
		maxDistance = "1280";
		coneInsideAngle = "360";
		coneOutsideAngle = "360";
		coneOutsideVolume = "1";
		coneVector = "0 0 1";
		loopCount = "-1";
		minLoopGap = "0";
		maxLoopGap = "0";
		type = "EffectAudioType";
	};

	MissionCleanup.add(%fireball);
	MissionCleanup.add(%embers2);
	MissionCleanup.add(%firewind);

}



function rainSky(%sky)
{
	if($CurrentSky $= "rain")
		return;

	MessageAll('Msg', "\c2Looks like a storm is brewing.");

	removeSky(%sky);

	new Sky(Sky)
	{
		position = "0 0 0";
		rotation = "1 0 0 0";
		scale = "1 1 1";
		cloudHeightPer[0] = "0.249971";
		cloudHeightPer[1] = "0.25";
		cloudHeightPer[2] = "0.05";
		cloudSpeed1 = "0.003";
		cloudSpeed2 = "0.001";
		cloudSpeed3 = "0.0008";
		useSkyTextures = "1";
		renderBottomTexture = "0";
		SkySolidColor = "0.520000 0.520000 0.520000 1.000000";
		fogColor = "0.520000 0.520000 0.520000 1.000000";
		materialList = "lush_dusk.dml";
		windVelocity = "1 0 0";
		windEffectPrecipitation = "1";

		cloudSpeed0 = "0.000000 0.000400";

		// The map's own distances and fog bands
		visibleDistance = $MapSky::visibleDistance;
		fogDistance = $MapSky::fogDistance;
		high_visibleDistance = $MapSky::high_visibleDistance;
		high_fogDistance = $MapSky::high_fogDistance;
		fogVolume1 = $MapSky::fogVolume[1];
		fogVolume2 = $MapSky::fogVolume[2];
		fogVolume3 = $MapSky::fogVolume[3];
		fogVolumeColor1 = $MapSky::fogVolumeColor[1];
		fogVolumeColor2 = $MapSky::fogVolumeColor[2];
		fogVolumeColor3 = $MapSky::fogVolumeColor[3];
		high_fogVolume1 = $MapSky::high_fogVolume[1];
		high_fogVolume2 = $MapSky::high_fogVolume[2];
		high_fogVolume3 = $MapSky::high_fogVolume[3];
		isCmdSky = "1";
	};

	MissionCleanup.add(Sky);

	//Requires RainNoSound Datablock in weather.cs
	%rain = new Precipitation(Precipitation)
	{
		position = "-336.859 -631.623 191.648";
		rotation = "1 0 0 0";
		scale = "1 1 1";
		dataBlock = "RainNoSound";
		lockCount = "0";
		homingCount = "0";
		percentage = "1";
		color1 = "0.600000 0.650000 0.680000 1.000000";
		color2 = "-1.000000 0.000000 0.000000 1.000000";
		color3 = "-1.000000 0.000000 0.000000 1.000000";
		offsetSpeed = "0.25";
		minVelocity = "1.25";
		maxVelocity = "4";
		maxNumDrops = "1000";
		maxRadius = "80";
		isCmdSky = "1";
	};
	%lightning = new Lightning(Lightning)
	{
		position = "-274.935 -143.111 353.049";
		rotation = "1 0 0 0";
		scale = "512 512 300";
		dataBlock = "DefaultStorm";
		lockCount = "0";
		homingCount = "0";
		strikesPerMinute = "12";
		strikeWidth = "2.5";
		chanceToHitTarget = "0.5";
		strikeRadius = "20";
		boltStartRadius = "20";
		color = "1.000000 1.000000 1.000000 1.000000";
		fadeColor = "0.100000 0.100000 1.000000 1.000000";
		useFog = "0";
		isCmdSky = "1";
	};
	%rainthunder =	new AudioEmitter(PlanetSoundEmitter)
	{
		position = "289.762 209.214 173.677";
		rotation = "1 0 0 0";
		scale = "1 1 1";
		fileName = "fx/environment/rumblingthunder.wav";
		useProfileDescription = "0";
		outsideAmbient = "1";
		volume = "1";
		isLooping = "1";
		is3D = "0";
		minDistance = "20";
		maxDistance = "1280";
		coneInsideAngle = "360";
		coneOutsideAngle = "360";
		coneOutsideVolume = "1";
		coneVector = "0 0 1";
		loopCount = "-1";
		minLoopGap = "0";
		maxLoopGap = "0";
		type = "EffectAudioType";
	};
	%rainsound =	new AudioEmitter(PlanetSoundEmitter)
	{
		position = "-361.683 451 83.9062";
		rotation = "1 0 0 0";
		scale = "1 1 1";
		profile = "Universal_Rain_Light_1";
		description = "AudioLooping2D";
		useProfileDescription = "1";
		outsideAmbient = "1";
		volume = "1";
		isLooping = "1";
		is3D = "1";
		minDistance = "20";
		maxDistance = "100";
		coneInsideAngle = "360";
		coneOutsideAngle = "360";
		coneOutsideVolume = "1";
		coneVector = "0 0 1";
		loopCount = "-1";
		minLoopGap = "0";
		maxLoopGap = "0";
		type = "EffectAudioType";
	};

	MissionCleanup.add(%rain);
	MissionCleanup.add(%lightning);
	MissionCleanup.add(%rainthunder);
	MissionCleanup.add(%rainsound);
}



function snowSky(%sky)
{
	if($CurrentSky $= "snow")
		return;

	MessageAll('Msg', "\c2The temperature seems to be dropping.");

	removeSky(%sky);
	removeSky(%sky);

	new Sky(Sky)
	{
		position = "0 0 0";
		rotation = "1 0 0 0";
		scale = "1 1 1";
		cloudHeightPer[0] = "0.349971";
		cloudHeightPer[1] = "0.25";
		cloudHeightPer[2] = "0.199973";
		cloudSpeed1 = "0.0001";
		cloudSpeed2 = "0.0002";
		cloudSpeed3 = "0.0003";
		useSkyTextures = "1";
		SkySolidColor = "0.365000 0.390000 0.420000 0.000000";
		fogColor = "0.650000 0.650000 0.700000 1.000000";
		materialList = "sky_ice_blue.dml";
		windVelocity = "1 0 0";
		windEffectPrecipitation = "0";

		cloudSpeed0 = "0.000000 0.000400";

		// The map's own distances and fog bands
		visibleDistance = $MapSky::visibleDistance;
		fogDistance = $MapSky::fogDistance;
		high_visibleDistance = $MapSky::high_visibleDistance;
		high_fogDistance = $MapSky::high_fogDistance;
		fogVolume1 = $MapSky::fogVolume[1];
		fogVolume2 = $MapSky::fogVolume[2];
		fogVolume3 = $MapSky::fogVolume[3];
		fogVolumeColor1 = $MapSky::fogVolumeColor[1];
		fogVolumeColor2 = $MapSky::fogVolumeColor[2];
		fogVolumeColor3 = $MapSky::fogVolumeColor[3];
		high_fogVolume1 = $MapSky::high_fogVolume[1];
		high_fogVolume2 = $MapSky::high_fogVolume[2];
		high_fogVolume3 = $MapSky::high_fogVolume[3];
		isCmdSky = "1";
	};

	MissionCleanup.add(Sky);

	%snow = new Precipitation(Precipitation)
	{
		position = "0 0 0";
		rotation = "1 0 0 0";
		scale = "1 1 1";
		dataBlock = "Snow";
		percentage = "1";
		color1 = "1.000000 1.000000 1.000000 1.000000";
		color2 = "-1.000000 0.000000 0.000000 1.000000";
		color3 = "-1.000000 0.000000 0.000000 1.000000";
		offsetSpeed = "0.25";
		minVelocity = "0.25";
		maxVelocity = "1.5";
		maxNumDrops = "2000";
		maxRadius = "125";
		isCmdSky = "1";
	};
	%snowwind =	new AudioEmitter(PlanetSoundEmitter)
	{
		position = "289.762 209.214 173.677";
		rotation = "1 0 0 0";
		scale = "1 1 1";
		fileName = "fx/environment/coldwind1.wav";
		useProfileDescription = "0";
		outsideAmbient = "1";
		volume = "1";
		isLooping = "1";
		is3D = "0";
		minDistance = "20";
		maxDistance = "1280";
		coneInsideAngle = "360";
		coneOutsideAngle = "360";
		coneOutsideVolume = "1";
		coneVector = "0 0 1";
		loopCount = "-1";
		minLoopGap = "0";
		maxLoopGap = "0";
		type = "EffectAudioType";
	};

	MissionCleanup.add(%snow);
	MissionCleanup.add(%snowwind);
}


function sandSky(%sky)
{
	if($CurrentSky $= "sand")
		return;

	MessageAll('Msg', "\c2Visibility looks like its getting low.");

	removeSky(%sky);
	removeSky(%sky);

	new Sky(Sky)
	{
		position = "-1216 -848 0";
		rotation = "1 0 0 0";
		scale = "1 1 1";
		cloudHeightPer[0] = "0.349971";
		cloudHeightPer[1] = "0.25";
		cloudHeightPer[2] = "0.199973";
		cloudSpeed1 = "0.0001";
		cloudSpeed2 = "0.0002";
		cloudSpeed3 = "0.0003";
		useSkyTextures = "1";
		renderBottomTexture = "0";
		SkySolidColor = "0.390000 0.390000 0.390000 0.000000";
		fogColor = "0.941100 0.858800 0.490000 1.000000";
		materialList = "Lush_l4.dml";
		windVelocity = "1 0 0";
		windEffectPrecipitation = "0";

		cloudSpeed0 = "0.000000 0.000000";

		// The map's own distances and fog bands
		visibleDistance = $MapSky::visibleDistance;
		fogDistance = $MapSky::fogDistance;
		high_visibleDistance = $MapSky::high_visibleDistance;
		high_fogDistance = $MapSky::high_fogDistance;
		fogVolume1 = $MapSky::fogVolume[1];
		fogVolume2 = $MapSky::fogVolume[2];
		fogVolume3 = $MapSky::fogVolume[3];
		fogVolumeColor1 = $MapSky::fogVolumeColor[1];
		fogVolumeColor2 = $MapSky::fogVolumeColor[2];
		fogVolumeColor3 = $MapSky::fogVolumeColor[3];
		high_fogVolume1 = $MapSky::high_fogVolume[1];
		high_fogVolume2 = $MapSky::high_fogVolume[2];
		high_fogVolume3 = $MapSky::high_fogVolume[3];
		isCmdSky = "1";
	};

	MissionCleanup.add(Sky);

	%sandwind =	new AudioEmitter(PlanetSoundEmitter)
	{
		position = "289.762 209.214 173.677";
		rotation = "1 0 0 0";
		scale = "1 1 1";
		fileName = "fx/environment/snowstorm2.wav";
		useProfileDescription = "0";
		outsideAmbient = "1";
		volume = "1";
		isLooping = "1";
		is3D = "0";
		minDistance = "20";
		maxDistance = "1280";
		coneInsideAngle = "360";
		coneOutsideAngle = "360";
		coneOutsideVolume = "1";
		coneVector = "0 0 1";
		loopCount = "-1";
		minLoopGap = "0";
		maxLoopGap = "0";
		type = "EffectAudioType";
	};

	MissionCleanup.add(%sandwind);
}


function niceSky(%sky)
{
	removeSky(%sky);
	removeSky(%sky);

	if($niceSkyNumber $= "" || $niceSkyNumber $= 4)
	{
		new Sky(Sky)
		{
			position = "-1216 -848 0";
			rotation = "1 0 0 0";
			scale = "1 1 1";
			cloudHeightPer[0] = "0.349971";
			cloudHeightPer[1] = "0.25";
			cloudHeightPer[2] = "0.199973";
			cloudSpeed1 = "0.0001";
			cloudSpeed2 = "0.0002";
			cloudSpeed3 = "0.0003";
			useSkyTextures = "1";
			renderBottomTexture = "0";
			SkySolidColor = "0.390000 0.390000 0.390000 0.000000";
			fogColor = "0.800000 0.500000 0.300000 1.000000";
			materialList = "SOM_TR2_Armageddon.dml";
			windVelocity = "1 0 0";
			windEffectPrecipitation = "0";

			cloudSpeed0 = "0.000000 0.000000";

			// The map's own distances and fog bands
			visibleDistance = $MapSky::visibleDistance;
			fogDistance = $MapSky::fogDistance;
			high_visibleDistance = $MapSky::high_visibleDistance;
			high_fogDistance = $MapSky::high_fogDistance;
			fogVolume1 = $MapSky::fogVolume[1];
			fogVolume2 = $MapSky::fogVolume[2];
			fogVolume3 = $MapSky::fogVolume[3];
			fogVolumeColor1 = $MapSky::fogVolumeColor[1];
			fogVolumeColor2 = $MapSky::fogVolumeColor[2];
			fogVolumeColor3 = $MapSky::fogVolumeColor[3];
			high_fogVolume1 = $MapSky::high_fogVolume[1];
			high_fogVolume2 = $MapSky::high_fogVolume[2];
			high_fogVolume3 = $MapSky::high_fogVolume[3];
			isCmdSky = "1";
		};

		MissionCleanup.add(Sky);
		$niceSkyNumber = 1;
	}
	else if($niceSkyNumber $= 1)
	{
		new Sky(Sky)
		{
			position = "-1024 -1024 0";
			rotation = "1 0 0 0";
			scale = "1 1 1";
			cloudHeightPer[0] = "0.349971";
			cloudHeightPer[1] = "0.25";
			cloudHeightPer[2] = "0.199973";
			cloudSpeed1 = "0.0001";
			cloudSpeed2 = "0.0002";
			cloudSpeed3 = "0.0003";
			useSkyTextures = "1";
			renderBottomTexture = "0";
			SkySolidColor = "1.000000 1.000000 1.000000 1.000000";
			fogColor = "0.200000 0.200000 0.200000 0.000000";
			materialList = "Euro4_Bleed.dml";
			windVelocity = "1 1 1";
			windEffectPrecipitation = "0";

			cloudSpeed0 = "0.900000 0.900000";

			// The map's own distances and fog bands
			visibleDistance = $MapSky::visibleDistance;
			fogDistance = $MapSky::fogDistance;
			high_visibleDistance = $MapSky::high_visibleDistance;
			high_fogDistance = $MapSky::high_fogDistance;
			fogVolume1 = $MapSky::fogVolume[1];
			fogVolume2 = $MapSky::fogVolume[2];
			fogVolume3 = $MapSky::fogVolume[3];
			fogVolumeColor1 = $MapSky::fogVolumeColor[1];
			fogVolumeColor2 = $MapSky::fogVolumeColor[2];
			fogVolumeColor3 = $MapSky::fogVolumeColor[3];
			high_fogVolume1 = $MapSky::high_fogVolume[1];
			high_fogVolume2 = $MapSky::high_fogVolume[2];
			high_fogVolume3 = $MapSky::high_fogVolume[3];
			isCmdSky = "1";
		};

		MissionCleanup.add(Sky);
		$niceSkyNumber = 2;
	}
	else if($niceSkyNumber $= 2)
	{
		new Sky(Sky)
		{
			position = "0 0 0";
			rotation = "1 0 0 0";
			scale = "1 1 1";
			cloudHeightPer[0] = "0.349971";
			cloudHeightPer[1] = "0.25";
			cloudHeightPer[2] = "0.199973";
			cloudSpeed1 = "0.0001";
			cloudSpeed2 = "0.0002";
			cloudSpeed3 = "0.0003";
			useSkyTextures = "1";
			renderBottomTexture = "0";
			SkySolidColor = "0.260000 0.410000 0.440000 1.000000";
			fogColor = "0.260000 0.410000 0.440000 1.000000";
			materialList = "Starfallen.dml";
			windVelocity = "1 0 0";
			windEffectPrecipitation = "0";

			cloudSpeed0 = "0.0000003 0.0000003";

			// The map's own distances and fog bands
			visibleDistance = $MapSky::visibleDistance;
			fogDistance = $MapSky::fogDistance;
			high_visibleDistance = $MapSky::high_visibleDistance;
			high_fogDistance = $MapSky::high_fogDistance;
			fogVolume1 = $MapSky::fogVolume[1];
			fogVolume2 = $MapSky::fogVolume[2];
			fogVolume3 = $MapSky::fogVolume[3];
			fogVolumeColor1 = $MapSky::fogVolumeColor[1];
			fogVolumeColor2 = $MapSky::fogVolumeColor[2];
			fogVolumeColor3 = $MapSky::fogVolumeColor[3];
			high_fogVolume1 = $MapSky::high_fogVolume[1];
			high_fogVolume2 = $MapSky::high_fogVolume[2];
			high_fogVolume3 = $MapSky::high_fogVolume[3];
			isCmdSky = "1";
		};

		MissionCleanup.add(Sky);
		$niceSkyNumber = 3;
	}
	else if($niceSkyNumber $= 3)
	{
		new Sky(Sky)
		{
			position = "-1216 -848 0";
			rotation = "1 0 0 0";
			scale = "1 1 1";
			cloudHeightPer[0] = "0.349971";
			cloudHeightPer[1] = "0.25";
			cloudHeightPer[2] = "0.199973";
			cloudSpeed1 = "0.0001";
			cloudSpeed2 = "0.0002";
			cloudSpeed3 = "0.0003";
			useSkyTextures = "1";
			renderBottomTexture = "0";
			SkySolidColor = "0.390000 0.390000 0.390000 0.000000";
			fogColor = "0.500000 0.610000 0.600000 1.000000";
			materialList = "flingsky03.dml";
			windVelocity = "1 0 0";
			windEffectPrecipitation = "0";

			cloudSpeed0 = "0.000000 0.000000";

			// The map's own distances and fog bands
			visibleDistance = $MapSky::visibleDistance;
			fogDistance = $MapSky::fogDistance;
			high_visibleDistance = $MapSky::high_visibleDistance;
			high_fogDistance = $MapSky::high_fogDistance;
			fogVolume1 = $MapSky::fogVolume[1];
			fogVolume2 = $MapSky::fogVolume[2];
			fogVolume3 = $MapSky::fogVolume[3];
			fogVolumeColor1 = $MapSky::fogVolumeColor[1];
			fogVolumeColor2 = $MapSky::fogVolumeColor[2];
			fogVolumeColor3 = $MapSky::fogVolumeColor[3];
			high_fogVolume1 = $MapSky::high_fogVolume[1];
			high_fogVolume2 = $MapSky::high_fogVolume[2];
			high_fogVolume3 = $MapSky::high_fogVolume[3];
			isCmdSky = "1";
		};

		MissionCleanup.add(Sky);
		$niceSkyNumber = 4;
	}
}

function fireworksSky(%sky)
{
	if($CurrentSky $= "fireworks")
	{
		schedule(1500, 0, "dtCommandsReset");
		return;
	}

	removeSky(%sky);

	new Sky(Sky)
	{
		position = "0 0 0";
		rotation = "1 0 0 0";
		scale = "1 1 1";
		cloudHeightPer[0] = "0.349971";
		cloudHeightPer[1] = "0.25";
		cloudHeightPer[2] = "0.199973";
		cloudSpeed1 = "0.0001";
		cloudSpeed2 = "0.0002";
		cloudSpeed3 = "0.0003";
		useSkyTextures = "1";
		renderBottomTexture = "0";
		SkySolidColor = "0.260000 0.410000 0.440000 1.000000";
		fogColor = "0.260000 0.410000 0.440000 1.000000";
		materialList = "Starfallen.dml";
		windVelocity = "1 0 0";
		windEffectPrecipitation = "0";

		cloudSpeed0 = "0.0000003 0.0000003";

		// The map's own distances and fog bands
		visibleDistance = $MapSky::visibleDistance;
		fogDistance = $MapSky::fogDistance;
		high_visibleDistance = $MapSky::high_visibleDistance;
		high_fogDistance = $MapSky::high_fogDistance;
		fogVolume1 = $MapSky::fogVolume[1];
		fogVolume2 = $MapSky::fogVolume[2];
		fogVolume3 = $MapSky::fogVolume[3];
		fogVolumeColor1 = $MapSky::fogVolumeColor[1];
		fogVolumeColor2 = $MapSky::fogVolumeColor[2];
		fogVolumeColor3 = $MapSky::fogVolumeColor[3];
		high_fogVolume1 = $MapSky::high_fogVolume[1];
		high_fogVolume2 = $MapSky::high_fogVolume[2];
		high_fogVolume3 = $MapSky::high_fogVolume[3];
		isCmdSky = "1";
	};

	MissionCleanup.add(Sky);

	schedule(1500, 0, "fireworkLoop");
}

function fireworkLoop()
{
	if($CurrentSky !$= "fireworks" || !ClientGroup.getCount())
		return;

	// find a random client.
	%client = ClientGroup.getObject(getRandom(ClientGroup.getCount() - 1));

	if(isObject(%client.player) && isObject(Game))
	{
		%distance = Sky.visibleDistance;
		if(!%distance || %distance > 250)
			%distance = 250;

		%position = %client.player.position;
		// Vary by half of the visible distance.
		%neg = getRandom(0, 1) - 1;
		%x = getWord(%position, 0) + ((%distance - getRandom(%distance / 2)) * %neg);
		%neg = getRandom(0, 1) - 1; // Randomize it again.
		%y = getWord(%position, 1) + ((%distance - getRandom(%distance / 2)) * %neg);
		%z = getWord(%position, 2) + (%distance - getRandom(%distance / 2));

		%random = getRandom(1, $fireworkDatablockCount);
		explodeFirework(%x SPC %y SPC %z, %random);
	}

	$fireworkSchedule = schedule(250 + getRandom(1500), 0, "fireworkLoop");
}

function explodeFirework(%position, %id)
{
	%emitter = new ParticleEmissionDummy()
	{
		position = %position;
		rotation = "1 0 0 0";
		scale = "1 1 1";
		datablock = "defaultEmissionDummy";
		emitter = "FireworksEmitter" @ %id;
		velocity = "1";
	};

	//echo(%emitter.position);
	//serverPlay3d(dtFireworksSound, %emitter.position);
	MissionCleanup.add(%emitter);
	%emitter.schedule(1250, "delete");
}

datablock AudioProfile(dtFireworksSound)
{
   filename    = "fx/weapons/mortar_explode_UW.wav";
   description = AudioBomb3d;
   preload = true;
};

function spookySky(%sky)
{
	if($CurrentSky $= "spookySky")
	{
		schedule(1500, 0, "dtCommandsReset");
		return;
	}

	removeSky(%sky);

	new Sky(Sky) {
		position = "0 0 0";
		rotation = "1 0 0 0";
		scale = "1 1 1";
		cloudHeightPer[0] = "0.349971";
		cloudHeightPer[1] = "0.25";
		cloudHeightPer[2] = "0.199973";
		cloudSpeed1 = "0.0001";
		cloudSpeed2 = "0.0002";
		cloudSpeed3 = "0.0003";
		useSkyTextures = "1";
		renderBottomTexture = "0";
		SkySolidColor = "0.000000 0.000000 0.000000 1.000000";
		fogColor = "0.000000 0.000000 0.000000 1.000000";
		materialList = "nef_night1.dml";
		windVelocity = "1 0 0";
		windEffectPrecipitation = "0";

		locked = "true";
		cloudSpeed0 = "0.000000 0.000000";

		// The map's own distances and fog bands
		visibleDistance = $MapSky::visibleDistance;
		fogDistance = $MapSky::fogDistance;
		high_visibleDistance = $MapSky::high_visibleDistance;
		high_fogDistance = $MapSky::high_fogDistance;
		fogVolume1 = $MapSky::fogVolume[1];
		fogVolume2 = $MapSky::fogVolume[2];
		fogVolume3 = $MapSky::fogVolume[3];
		fogVolumeColor1 = $MapSky::fogVolumeColor[1];
		fogVolumeColor2 = $MapSky::fogVolumeColor[2];
		fogVolumeColor3 = $MapSky::fogVolumeColor[3];
		high_fogVolume1 = $MapSky::high_fogVolume[1];
		high_fogVolume2 = $MapSky::high_fogVolume[2];
		high_fogVolume3 = $MapSky::high_fogVolume[3];
		isCmdSky = "1";
	};

	MissionCleanup.add(Sky);

	schedule(1500, 0, "spookyFireworkLoop");
}

function spookyFireworkLoop()
{
	if($CurrentSky !$= "spookySky" || !ClientGroup.getCount())
		return;

	// find a random client.
	%client = ClientGroup.getObject(getRandom(ClientGroup.getCount() - 1));

	if(isObject(%client.player) && isObject(Game))
	{
		%distance = Sky.visibleDistance;
		if(!%distance || %distance > 250)
			%distance = 250;

		%position = %client.player.position;
		// Vary by half of the visible distance.
		%neg = getRandom(0, 1) - 1;
		%x = getWord(%position, 0) + ((%distance - getRandom(%distance / 2)) * %neg);
		%neg = getRandom(0, 1) - 1; // Randomize it again.
		%y = getWord(%position, 1) + ((%distance - getRandom(%distance / 2)) * %neg);
		%z = getWord(%position, 2) + (%distance - getRandom(%distance / 2));

		explodeFirework(%x SPC %y SPC %z, 7); //Orange Only
		explodeFirework(%x SPC %y SPC %z, 6); //Purple Only
	}

	$fireworkSchedule = schedule(250 + getRandom(1500), 0, "spookyFireworkLoop");
}

/////////////////////////////////////////////////////////////////////////////

datablock PrecipitationData(RainNoSound)
{
   type = 0;
   //soundProfile = "Universal_Rain_Light_1";
   materialList = "raindrops.dml";
   sizeX = 0.2;
   sizeY = 0.45;

   movingBoxPer = 0.35;
   divHeightVal = 1.5;
   sizeBigBox = 1;
   topBoxSpeed = 20;
   frontBoxSpeed = 30;
   topBoxDrawPer = 0.5;
   bottomDrawHeight = 40;
   skipIfPer = -0.3;
   bottomSpeedPer = 1.0;
   frontSpeedPer = 1.5;
   frontRadiusPer = 0.5;

};

$fireworkDatablockCount = 8;

// Red fireworks
datablock ParticleData(FireworksParticle1)
{
	dragCoefficient = 0;
	gravityCoefficient = 1;
	windCoefficient = 1;

	inheritedVelFactor = 0;
	constantAcceleration = 0;

	lifetimeMS = 2000;
	lifetimeVarianceMS = 200;

	textureName = "special/crescent3";

	colors[0] = "1 0.2 0.2 1";
	colors[1] = "1 0.2 0.2 1";
	colors[2] = "1 0.2 0.2 0.75";

	sizes[0]      = 20.0;
	sizes[1]      = 40.0;
	sizes[2]      = 60.0;

	times[0]      = 0.0;
	times[1]      = 0.5;
	times[2]      = 1.0;
};

datablock ParticleEmitterData(FireworksEmitter1)
{
	ejectionPeriodMS = 2;
	periodVarianceMS = 0;

	ejectionVelocity = 70;
	velocityVariance = 20;

	ejectionOffset = 0;

	thetaMin = 0;
	thetaMax = 180;

	phiReferenceVel = 0;
	phiVariance = 360;

	overrideAdvances = false;
	orientParticles = true;

	lifeTimeMS = 250;

	particles = "FireworksParticle1";
};

// Blue fireworks
datablock ParticleData(FireworksParticle2)
{
	dragCoefficient = 0;
	gravityCoefficient = 1;
	windCoefficient = 1;

	inheritedVelFactor = 0;
	constantAcceleration = 0;

	lifetimeMS = 2000;
	lifetimeVarianceMS = 200;

	textureName = "special/crescent3";

	colors[0] = "0.2 0.2 1 1";
	colors[1] = "0.2 0.2 1 1";
	colors[2] = "0.2 0.2 1 0.75";

	sizes[0]      = 20.0;
	sizes[1]      = 40.0;
	sizes[2]      = 60.0;

	times[0]      = 0.0;
	times[1]      = 0.5;
	times[2]      = 1.0;
};

datablock ParticleEmitterData(FireworksEmitter2)
{
	ejectionPeriodMS = 2;
	periodVarianceMS = 0;

	ejectionVelocity = 70;
	velocityVariance = 20;

	ejectionOffset = 0;

	thetaMin = 0;
	thetaMax = 180;

	phiReferenceVel = 0;
	phiVariance = 360;

	overrideAdvances = false;
	orientParticles = true;

	lifeTimeMS = 250;

	particles = "FireworksParticle2";
};

// Yellow fireworks
datablock ParticleData(FireworksParticle3)
{
	dragCoefficient = 0;
	gravityCoefficient = 1;
	windCoefficient = 1;

	inheritedVelFactor = 0;
	constantAcceleration = 0;

	lifetimeMS = 2000;
	lifetimeVarianceMS = 200;

	textureName = "special/crescent3";

	colors[0] = "1 0.6 0.2 1";
	colors[1] = "1 0.6 0.2 1";
	colors[2] = "1 0.6 0.2 0.75";

	sizes[0]      = 20.0;
	sizes[1]      = 40.0;
	sizes[2]      = 60.0;

	times[0]      = 0.0;
	times[1]      = 0.5;
	times[2]      = 1.0;
};

datablock ParticleEmitterData(FireworksEmitter3)
{
	ejectionPeriodMS = 2;
	periodVarianceMS = 0;

	ejectionVelocity = 70;
	velocityVariance = 20;

	ejectionOffset = 0;

	thetaMin = 0;
	thetaMax = 180;

	phiReferenceVel = 0;
	phiVariance = 360;

	overrideAdvances = false;
	orientParticles = true;

	lifeTimeMS = 250;

	particles = "FireworksParticle3";
};

// Green fireworks
datablock ParticleData(FireworksParticle4)
{
	dragCoefficient = 0;
	gravityCoefficient = 1;
	windCoefficient = 1;

	inheritedVelFactor = 0;
	constantAcceleration = 0;

	lifetimeMS = 2000;
	lifetimeVarianceMS = 200;

	textureName = "special/crescent3";

	colors[0] = "0.2 1 0.2 1";
	colors[1] = "0.2 1 0.2 1";
	colors[2] = "0.2 1 0.2 0.75";

	sizes[0]      = 20.0;
	sizes[1]      = 40.0;
	sizes[2]      = 60.0;

	times[0]      = 0.0;
	times[1]      = 0.5;
	times[2]      = 1.0;
};

datablock ParticleEmitterData(FireworksEmitter4)
{
	ejectionPeriodMS = 2;
	periodVarianceMS = 0;

	ejectionVelocity = 70;
	velocityVariance = 20;

	ejectionOffset = 0;

	thetaMin = 0;
	thetaMax = 180;

	phiReferenceVel = 0;
	phiVariance = 360;

	overrideAdvances = false;
	orientParticles = true;

	lifeTimeMS = 250;

	particles = "FireworksParticle4";
};

// White fireworks
datablock ParticleData(FireworksParticle5)
{
	dragCoefficient = 0;
	gravityCoefficient = 1;
	windCoefficient = 1;

	inheritedVelFactor = 0;
	constantAcceleration = 0;

	lifetimeMS = 2000;
	lifetimeVarianceMS = 200;

	textureName = "special/crescent3";

	colors[0] = "0 0 0 1";
	colors[1] = "0 0 0 1";
	colors[2] = "0 0 0 0.75";

	sizes[0]      = 20.0;
	sizes[1]      = 40.0;
	sizes[2]      = 60.0;

	times[0]      = 0.0;
	times[1]      = 0.5;
	times[2]      = 1.0;
};

datablock ParticleEmitterData(FireworksEmitter5)
{
	ejectionPeriodMS = 2;
	periodVarianceMS = 0;

	ejectionVelocity = 70;
	velocityVariance = 20;

	ejectionOffset = 0;

	thetaMin = 0;
	thetaMax = 180;

	phiReferenceVel = 0;
	phiVariance = 360;

	overrideAdvances = false;
	orientParticles = true;

	lifeTimeMS = 250;

	particles = "FireworksParticle5";
};

// Purple fireworks
datablock ParticleData(FireworksParticle6)
{
	dragCoefficient = 0;
	gravityCoefficient = 1;
	windCoefficient = 1;

	inheritedVelFactor = 0;
	constantAcceleration = 0;

	lifetimeMS = 2000;
	lifetimeVarianceMS = 200;

	textureName = "special/crescent3";

	colors[0] = "1 0.2 1 1";
	colors[1] = "1 0.2 1 1";
	colors[2] = "1 0.2 1 0.75";

	sizes[0]      = 20.0;
	sizes[1]      = 40.0;
	sizes[2]      = 60.0;

	times[0]      = 0.0;
	times[1]      = 0.5;
	times[2]      = 1.0;
};

datablock ParticleEmitterData(FireworksEmitter6)
{
	ejectionPeriodMS = 2;
	periodVarianceMS = 0;

	ejectionVelocity = 70;
	velocityVariance = 20;

	ejectionOffset = 0;

	thetaMin = 0;
	thetaMax = 180;

	phiReferenceVel = 0;
	phiVariance = 360;

	overrideAdvances = false;
	orientParticles = true;

	lifeTimeMS = 250;

	particles = "FireworksParticle6";
};

// Orange fireworks
datablock ParticleData(FireworksParticle7)
{
	dragCoefficient = 0;
	gravityCoefficient = 1;
	windCoefficient = 1;

	inheritedVelFactor = 0;
	constantAcceleration = 0;

	lifetimeMS = 2000;
	lifetimeVarianceMS = 200;

	textureName = "special/crescent3";

	colors[0] = "1 0.4 0.2 1";
	colors[1] = "1 0.4 0.2 1";
	colors[2] = "1 0.4 0.2 0.75";

	sizes[0]      = 20.0;
	sizes[1]      = 40.0;
	sizes[2]      = 60.0;

	times[0]      = 0.0;
	times[1]      = 0.5;
	times[2]      = 1.0;
};

datablock ParticleEmitterData(FireworksEmitter7)
{
	ejectionPeriodMS = 2;
	periodVarianceMS = 0;

	ejectionVelocity = 70;
	velocityVariance = 20;

	ejectionOffset = 0;

	thetaMin = 0;
	thetaMax = 180;

	phiReferenceVel = 0;
	phiVariance = 360;

	overrideAdvances = false;
	orientParticles = true;

	lifeTimeMS = 250;

	particles = "FireworksParticle7";
};

// Aqua fireworks
datablock ParticleData(FireworksParticle8)
{
	dragCoefficient = 0;
	gravityCoefficient = 1;
	windCoefficient = 1;

	inheritedVelFactor = 0;
	constantAcceleration = 0;

	lifetimeMS = 2000;
	lifetimeVarianceMS = 200;

	textureName = "special/crescent3";

	colors[0] = "0.2 1 1 1";
	colors[1] = "0.2 1 1 1";
	colors[2] = "0.2 1 1 0.75";

	sizes[0]      = 20.0;
	sizes[1]      = 40.0;
	sizes[2]      = 60.0;

	times[0]      = 0.0;
	times[1]      = 0.5;
	times[2]      = 1.0;
};

datablock ParticleEmitterData(FireworksEmitter8)
{
	ejectionPeriodMS = 2;
	periodVarianceMS = 0;

	ejectionVelocity = 70;
	velocityVariance = 20;

	ejectionOffset = 0;

	thetaMin = 0;
	thetaMax = 180;

	phiReferenceVel = 0;
	phiVariance = 360;

	overrideAdvances = false;
	orientParticles = true;

	lifeTimeMS = 250;

	particles = "FireworksParticle8";
};

// Reset
function dtCommandsReset()
{
	$CurrentSky = "";
}

// Mainly so Fireworks Loop wont extend into the next map
package dtCommandsReset
{

function DefaultGame::gameOver(%game)
{
	Parent::gameOver(%game);

	//Reset CurrentSky
	dtCommandsReset();
}

// Mainly so client wont crash when testing with fireworks enabled
function DestroyServer()
{
	Parent::DestroyServer();

	//Reset CurrentSky
	dtCommandsReset();
}

};

// Prevent package from being activated if it is already
if (!isActivePackage(dtCommandsReset))
    activatePackage(dtCommandsReset);

function sanitizeTag(%tag)
{
   // All standard-keyboard printable characters except backslash (triggers \cN color codes)
   %whitelist = " !\"#$%&'()*+,-./0123456789:;<=>?@ABCDEFGHIJKLMNOPQRSTUVWXYZ[]^_`abcdefghijklmnopqrstuvwxyz{|}~";
   %clean = "";

   for(%i = 0; %i < strlen(%tag); %i++)
   {
      %char = getSubStr(%tag, %i, 1);
      if(strchr(%whitelist, %char) !$= "")
         %clean = %clean @ %char;
   }

   return %clean;
}

function nameTagChange(%client, %tag, %append)
{
   if(isObject(%client) && !%client.isAiControlled())
   {
		%rawTag = %tag;
		%tag = sanitizeTag(%tag);

		// if($dtTagBlackList[%client.guid]){
		// 	messageClient(%client, 'MsgError', 'This client is blacklisted from using a clan tag.');
		// 	return;
	  	// }

		if(%tag !$= %rawTag){
			messageClient(%client, 'MsgError', 'Clan tag contains invalid characters.');
			return;
		}

		if(strLen(%tag) > 8){
			messageClient(%client, 'MsgError', 'Clan tag too long, maximum length is 8 characters.');
			return;
		}

		if(!%client.isTagWaiting)
		{
			%client.isTagWaiting = true;
			%client.tagWaitStart = getSimTime();
			%client.schedule(30000, ResetTagSwitchWait);

			%authInfo = %client.getAuthInfo();
			%rawname = getField( %authInfo, 0 );


			if ( %append ) {
				%name = "\cp\c6" @ %rawname @ "\c7" @ %tag @ "\co";
				%newname = "<color:FFFFFF>" @ %rawname @ "<color:FFF600>" @ %tag;
			}
			else {
				%name = "\cp\c7" @ %tag @ "\c6" @ %rawname @ "\co";
				%newname = "<color:FFF600>" @ %tag @ "<color:FFFFFF>" @ %rawname;
			}

			MessageAll( 'MsgClientNameChanged', "", %client.name, %name, %client );
			removeTaggedString(%client.name);
			%client.name = addTaggedString(%name);
			setTargetName(%client.target, %client.name);

			if(%client.team != 0) {
				Bottomprint( %client, "Your new name is " @ %newname , 5 ,1 );
			}
			else {
				messageClient( %client, "", 'Your new name is %1', %append ? %rawname @ %tag : %tag @ %rawname );
			}

			saveClanTag(%client, %tag, %append);
		}
		else
		{
			%wait = mFloor((30000 - (getSimTime() - %client.tagWaitStart)) / 1000);
			messageClient(%client, "", '\c3WAIT MESSAGE:\cr You must wait another %1 seconds', %wait);
		}
   }
}

// Persist the player's clan tag so it can be restored on their next connect.
$dtTagListFile = "prefs/dtTagList.cs";
$dtTagBlackList["123345"] = 1; // Example blacklisted GUID
$dtTagBlackList["1233456"] = 1; // Example blacklisted GUID
$dtTagBlackList["4120041"] = 1; // XZXZ 4120041

exec($dtTagListFile);
function saveClanTag(%client, %tag, %append)
{
	if(%client.guid $= "" || %client.guid == 0)
      return;

	if($dtTagBlackList[%client.guid])
		return;

	if(%client.isSmurf)
		return;

	if(%tag $= ""){
		$dtTagList::Tag[%client.guid] = "";
	}
	else{
   		$dtTagList::Tag[%client.guid] = %tag TAB %append;
	}
   export( "$dtTagList::*", $dtTagListFile, false );
}

function restoreClanTag(%client)
{
	if(!isObject(%client) || %client.isAiControlled())
      return;

	if(%client.guid $= "" || %client.guid == 0)
      return;

	if($dtTagBlackList[%client.guid])
		return;

	%tag = $dtTagList::Tag[%client.guid];
	if(%tag $= "")
		return;

	if(%client.isSmurf)
		return;

	%append = getField(%tag, 1);
	%tag = getField(%tag, 0);
	%tag = sanitizeTag(%tag);
	if(%tag $= ""){
		$dtTagList::Tag[%client.guid] = "";
		export( "$dtTagList::*", $dtTagListFile, false );
		return;
	}

   %rawname = %client.nameBase;
   %nameColor = %client.isSmurf ? "\c8" : "\c6";

   if ( %append )
      %name = "\cp" @ %nameColor @ %rawname @ "\c7" @ %tag @ "\co";
   else
      %name = "\cp\c7" @ %tag @ %nameColor @ %rawname @ "\co";

   MessageAll( 'MsgClientNameChanged', "", %client.name, %name, %client );
   removeTaggedString(%client.name);
   %client.name = addTaggedString(%name);
   setTargetName(%client.target, %client.name);
}

package dtTagRestore
{

function GameConnection::onConnect(%client, %name, %raceGender, %skin, %voice, %voicePitch)
{
   Parent::onConnect(%client, %name, %raceGender, %skin, %voice, %voicePitch);

   restoreClanTag(%client);
}

};

// Prevent package from being activated if it is already
if (!isActivePackage(dtTagRestore))
    activatePackage(dtTagRestore);

