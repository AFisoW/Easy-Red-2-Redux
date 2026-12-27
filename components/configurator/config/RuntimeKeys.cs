namespace Redux.Settings;
internal static class RuntimeKeys {
 internal static bool ReadsValue(string section,string key)=>(section+"|"+key) is
 "2d. Melee combat|ImprovedHitRegistration" or
 "2d. Melee combat|MinimumSweepRadiusMeters" or
 "4a. Tank physics|AccelerationMultiplier" or
 "6. Ordnance effects|AircraftBombBlastRadiusMultiplier" or
 "6. Ordnance effects|AircraftBombCraterRadiusMultiplier" or
 "6. Ordnance effects|AircraftBombInjuryRadiusMultiplier" or
 "6. Ordnance effects|AircraftBombOuterDamage" or
 "6. Ordnance effects|AircraftBombSuppression" or
 "6. Ordnance effects|AircraftBombSuppressionRadiusMultiplier" or
 "6. Ordnance effects|ArtilleryCraterRadiusMultiplier" or
 "6. Ordnance effects|ArtilleryInjuryRadiusMultiplier" or
 "6. Ordnance effects|ArtilleryOuterDamage" or
 "6. Ordnance effects|ArtilleryRoundCountMultiplier" or
 "6. Ordnance effects|ArtillerySuppression" or
 "6. Ordnance effects|ArtillerySuppressionRadiusMultiplier" or
 "6. Ordnance effects|BlastCoverEffectMultiplier" or
 "6. Ordnance effects|EnhancedFragmentation" or
 "6. Ordnance effects|ExplosionDustLifetimeMultiplier" or
 "6. Ordnance effects|ExtraFragmentChecksPerTarget" or
 "6. Ordnance effects|ExtraFragmentDamageMultiplier" or
 "6. Ordnance effects|FragmentRadiusMultiplier" or
 "6. Ordnance effects|GeneralExplosionSuppression" or
 "6. Ordnance effects|GeneralExplosionSuppressionRadiusMultiplier" or
 "6. Ordnance effects|GrenadeExplosionVisualScale" or
 "6. Ordnance effects|LargerAircraftBombBlast" or
 "6. Ordnance effects|LargerHeavyOrdnanceCraters" or
 "6. Ordnance effects|LayeredBlastEffects" or
 "6. Ordnance effects|LongerExplosionDust" or
 "6. Ordnance effects|LongerFireMissions" or
 "6. Ordnance effects|LongerSmokeEffects" or
 "6. Ordnance effects|MortarInjuryRadiusMultiplier" or
 "6. Ordnance effects|MortarOuterDamage" or
 "6. Ordnance effects|MortarSuppression" or
 "6. Ordnance effects|MortarSuppressionRadiusMultiplier" or
 "6. Ordnance effects|SmallExplosionAiThrowForceMultiplier" or
 "6. Ordnance effects|SmokeLifetimeMultiplier" or
 "6c. Aircraft flight physics|AerodynamicDrag" or
 "6c. Aircraft flight physics|AircraftFreeLookZoom" or
 "6c. Aircraft flight physics|DamageAffectsHandling" or
 "6c. Aircraft flight physics|Enabled" or
 "6c. Aircraft flight physics|EnginePowerMultiplier" or
 "6c. Aircraft flight physics|FreeLookSteering" or
 "6c. Aircraft flight physics|MousePointAiming" or
 "6c. Aircraft flight physics|PitchAuthority" or
 "6c. Aircraft flight physics|ProgressiveStalls" or
 "6c. Aircraft flight physics|RollAuthority" or
 "6c. Aircraft flight physics|RudderAuthority" or
 "6c. Aircraft flight physics|SimplifiedManualRoll" or
 "6c. Aircraft flight physics|TelemetryIntervalSeconds" or
 "6c. Aircraft flight physics|TelemetryLogging" or
 "6c. Aircraft flight physics|ThrottleControlsEnginePower" or
 "6c. Aircraft flight physics|WorldSpeedScale" or
 "6d. Aircraft instruments|Enabled" or
 "6d. Aircraft instruments|HudScale" or
 "6d. Aircraft instruments|ShowAltitudeAboveGround" or
 "6d. Aircraft instruments|UseKnotsAndFeet" or
 "6e. Bullet penetration|AddedRicochetChanceMultiplier" or
 "6e. Bullet penetration|AddedSmallArmsRicochets" or
 "6e. Bullet penetration|ArmorPiercingPropPenetrationStrength" or
 "6e. Bullet penetration|Enabled" or
 "6e. Bullet penetration|MaximumPropPenetrations" or
 "6e. Bullet penetration|OrdinaryRoundPenetrationStrength" or
 "7. Weapon presentation|HitDecalDurationSeconds" or
 "7. Weapon presentation|MachineGunOnlyTracers" or
 "7. Weapon presentation|MachineGunTracerRetention" or
 "7. Weapon presentation|TracerBrightness" or
 "7. Weapon presentation|TracerLengthMultiplier" or
 "7. Weapon presentation|TracerSizeMultiplier" or
 "7a. Player suppression effects|BlurEnabled" or
 "7a. Player suppression effects|BlurStrength" or
 "7a. Player suppression effects|NearMissRadiusMultiplier" or
 "7a. Player suppression effects|ShowDirectionMarker" or
 "7a. Player suppression effects|VignetteMultiplier" or
 "7a. Player suppression effects|WeaponWobbleMultiplier" or
 "7b. AI animation restraint|LeaderOnlyOrderGestures" or
 "7b. AI animation restraint|LeaderOrderGestureCooldownSeconds" or
 "7d. Audio balance|Enabled" or
 "7d. Audio balance|MaximumLoopedWeaponSounds" or
 "7d. Audio balance|MinimumRealAudioVoices" or
 "7d. Audio balance|MinimumVirtualAudioVoices" or
 "7d. Audio balance|PlayerFootstepVolumeMultiplier" or
 "7d. Audio balance|RaiseAudioVoiceCapacity" or
 "7d. Audio balance|TankGunVolumeMultiplier" or
 "7d. Audio balance|TankTrackVolumeMultiplier" or
 "7d. Audio balance|WeaponFireVolumeMultiplier" or
 "7e. First-person view|BinocularSensitivityReductionPercent" or
 "7e. First-person view|BinocularZoomMultiplier" or
 "7e. First-person view|BinocularsEnabled" or
 "7e. First-person view|BinocularsKey" or
 "7e. First-person view|CompassAlwaysVisible" or
 "7e. First-person view|CompassKey" or
 "7e. First-person view|CompassUseMils" or
 "7e. First-person view|FreeLookEnabled" or
 "7e. First-person view|FreeLookHorizontalArcDegrees" or
 "7e. First-person view|FreeLookKey" or
 "7e. First-person view|HeadshotDeathBlackout" or
 "7e. First-person view|HoldBreathZoomMultiplier" or
 "7e. First-person view|PlayerShadowEnabled" or
 "7e. First-person view|PlayerStaminaBarEnabled" or
 "7e. First-person view|PlayerStaminaMultiplier" or
 "7e. First-person view|RealisticAimFatigueEnabled" or
 "7e. First-person view|UnsupportedAimFatigueSeconds" or
 "7f. Multiplayer nameplates|ContextualSquadNameRangeMeters" or
 "7f. Multiplayer nameplates|ContextualSquadNamesEnabled" or
 "7f. Multiplayer nameplates|HidePlayerNamesInSameVehicle" or
 "7f. Multiplayer nameplates|ImmersiveWorldHudEnabled" or
 "7f. Multiplayer nameplates|KeepPlayerNamesWithHudDisabled" or
 "7f. Multiplayer nameplates|LeaveSquadRedeployEnabled" or
 "7g. Vehicle aiming|CustomVehicleZoom" or
 "7g. Vehicle aiming|DirectTurretAimingEnabled" or
 "7g. Vehicle aiming|GunnerCameraFullEffectDegrees" or
 "7g. Vehicle aiming|GunnerCameraHeightMeters" or
 "7g. Vehicle aiming|GunnerCameraSetbackMeters" or
 "7g. Vehicle aiming|GunnerCameraSideOffsetMeters" or
 "7g. Vehicle aiming|GunnerCameraStrengthPercent" or
 "7g. Vehicle aiming|LockGunnerViewElevation" or
 "7g. Vehicle aiming|MountedAimSensitivity" or
 "7g. Vehicle aiming|ShowGroundVehicleAimRings" or
 "7g. Vehicle aiming|UnstabilizedGunsightEnabled" or
 "7g. Vehicle aiming|ZoomSensitivityReductionPercent" or
 "7h. Animation quality|KeepHighQualityDistantAnimations" or
 "7h. Animation quality|RagdollMomentumEnabled" or
 "7h. Animation quality|RagdollMomentumMaximumSpeed" or
 "7h. Animation quality|RagdollMomentumMultiplier" or
 "7i. Settings menu|DisabledSwitchSnapshot" or
 "7k. Spectator view|SpectatorHudEnabled" or
 "7k. Spectator view|SpectatorHudToggleKey" or
 "AI - Attack posture bonuses|AttackPostureAccuracySpreadMultiplier" or
 "AI - Attack posture bonuses|AttackPostureBonusesEnabled" or
 "AI - Attack posture bonuses|AttackPostureSuppressionReceivedMultiplier" or
 "AI - Attack posture bonuses|AttackPostureTankAccuracySpreadMultiplier" or
 "AI - Core behavior|Accuracy" or
 "AI - Core behavior|Aggressiveness" or
 "AI - Core behavior|ReactionSpeed" or
 "AI - Core behavior|SuppressionResistance" or
 "AI - Defense|AssignmentCooldownSeconds" or
 "AI - Defense|Enabled" or
 "AI - Defense|EnemyTankResponseRangeMeters" or
 "AI - Defense|EngageInfantryWhenNoVehicleTarget" or
 "AI - Defense|MinimumGunCaliberMm" or
 "AI - Defense|StaffAbandonedVehicleGuns" or
 "AI - Defense|WeaponSearchRadiusMeters" or
 "AI - Diagnostics|DeferredInteropHandleCleanup" or
 "AI - Diagnostics|IncrementalGarbageCollection" or
 "AI - Diagnostics|IncrementalGarbageCollectionSliceMicroseconds" or
 "AI - Diagnostics|InstallGameplayPatches" or
 "AI - Diagnostics|StutterProbeEnabled" or
 "AI - Diagnostics|VerboseLogging" or
 "AI - Diagnostics|VisualDebugEventHistorySeconds" or
 "AI - Diagnostics|VisualDebugMaximumActors" or
 "AI - Diagnostics|VisualDebugMaximumDistanceMeters" or
 "AI - Diagnostics|VisualDebugStartEnabled" or
 "AI - Diagnostics|VisualDebugToggleKey" or
 "AI - Infantry tactics - Battle chatter|Enabled" or
 "AI - Infantry tactics - Battle chatter|IndividualCooldownSeconds" or
 "AI - Infantry tactics - Battle chatter|NewContactCalloutChance" or
 "AI - Infantry tactics - Battle chatter|RoutineCalloutChance" or
 "AI - Infantry tactics - Battle chatter|RoutineMaximumIntervalSeconds" or
 "AI - Infantry tactics - Battle chatter|RoutineMinimumIntervalSeconds" or
 "AI - Infantry tactics - Battle chatter|SquadCooldownSeconds" or
 "AI - Infantry tactics - Casualty suppression|DeathRadiusMeters" or
 "AI - Infantry tactics - Casualty suppression|DeathSuppression" or
 "AI - Infantry tactics - Casualty suppression|Enabled" or
 "AI - Infantry tactics - Casualty suppression|WoundRadiusMeters" or
 "AI - Infantry tactics - Casualty suppression|WoundSuppression" or
 "AI - Infantry tactics - Close quarters|CloseQuartersRangeMeters" or
 "AI - Infantry tactics - Close quarters|Enabled" or
 "AI - Infantry tactics - Close quarters|MinimumPeripheralAwarenessMeters" or
 "AI - Infantry tactics - Close quarters|PointBlankAcquisitionSeconds" or
 "AI - Infantry tactics - Close quarters|SpreadMultiplierAtPointBlank" or
 "AI - Infantry tactics - Combat safety|AntiTankGrenadeThrows" or
 "AI - Infantry tactics - Combat safety|FriendlyFireChecks" or
 "AI - Infantry tactics - Combat safety|GrenadeCooldownSeconds" or
 "AI - Infantry tactics - Combat safety|GrenadeFriendlySafetyRadiusMeters" or
 "AI - Infantry tactics - Combat safety|GrenadeMaximumRangeMeters" or
 "AI - Infantry tactics - Combat safety|GrenadeMinimumRangeMeters" or
 "AI - Infantry tactics - Combat safety|GrenadeThrowLikelihood" or
 "AI - Infantry tactics - Combat safety|HandheldLaneRadiusMeters" or
 "AI - Infantry tactics - Combat safety|KneeMortarFireLikelihood" or
 "AI - Infantry tactics - Combat safety|MountedLaneRadiusMeters" or
 "AI - Infantry tactics - Contact response|AttackFiringHoldSeconds" or
 "AI - Infantry tactics - Contact response|CoverSearchRadiusMeters" or
 "AI - Infantry tactics - Contact response|Enabled" or
 "AI - Infantry tactics - Contact response|EngagementHaltDistanceMeters" or
 "AI - Infantry tactics - Contact response|ImmediateFireDistanceMeters" or
 "AI - Infantry tactics - Contact response|ImprovisedCover" or
 "AI - Infantry tactics - Contact response|MaximumAttackCombatHaltSeconds" or
 "AI - Infantry tactics - Contact response|MinimumSoldierSeparationMeters" or
 "AI - Infantry tactics - Contact response|StepClearOfStackedSquadmates" or
 "AI - Infantry tactics - Contact response|SuppressKnownTargets" or
 "AI - Infantry tactics - Danger|CrouchSuppressionReleaseThreshold" or
 "AI - Infantry tactics - Danger|CrouchSuppressionThreshold" or
 "AI - Infantry tactics - Danger|Enabled" or
 "AI - Infantry tactics - Danger|FlameEscapeDistanceMeters" or
 "AI - Infantry tactics - Danger|FlameSafetyMarginMeters" or
 "AI - Infantry tactics - Danger|MaximumPinnedSeconds" or
 "AI - Infantry tactics - Danger|MountedGunnerDuckSuppressionThreshold" or
 "AI - Infantry tactics - Danger|MountedGunnerMinimumDuckSeconds" or
 "AI - Infantry tactics - Danger|MountedGunnerRiseSettleSeconds" or
 "AI - Infantry tactics - Danger|MountedGunnerRiseSuppressionThreshold" or
 "AI - Infantry tactics - Danger|MountedGunnerSuppressionDuck" or
 "AI - Infantry tactics - Danger|PinnedImmunitySeconds" or
 "AI - Infantry tactics - Danger|PinnedMinimumSeconds" or
 "AI - Infantry tactics - Danger|ProneReleaseSuppressionThreshold" or
 "AI - Infantry tactics - Danger|ProneSuppressionThreshold" or
 "AI - Infantry tactics - Movement|PreventReloadingAndBandagingWhileCrawling" or
 "AI - Infantry tactics - Moving fire|LauncherAccuracySpreadMultiplier" or
 "AI - Infantry tactics - Moving fire|LauncherMaximumEngagementDistanceMeters" or
 "AI - Infantry tactics - Moving fire|RestrictMovingFire" or
 "AI - Infantry tactics - Moving fire|RifleMovingFireMaxDistanceMeters" or
 "AI - Infantry tactics - Moving fire|SmgMaximumEngagementDistanceMeters" or
 "AI - Infantry tactics - Perception|CloseTargetAcquisitionSeconds" or
 "AI - Infantry tactics - Perception|DistantTargetAcquisitionRangeMeters" or
 "AI - Infantry tactics - Perception|DistantTargetAcquisitionSeconds" or
 "AI - Infantry tactics - Perception|Enabled" or
 "AI - Infantry tactics - Perception|HorizontalFovDegrees" or
 "AI - Infantry tactics - Perception|NearbyTargetSharingRadiusMeters" or
 "AI - Infantry tactics - Perception|PeripheralAwarenessDistance" or
 "AI - Infantry tactics - Perception|TargetMemorySeconds" or
 "AI - Infantry tactics - Suppression|Enabled" or
 "AI - Infantry tactics - Suppression|FovMultiplierAtMaximumSuppression" or
 "AI - Infantry tactics - Suppression|MemoryMultiplierAtMaximumSuppression" or
 "AI - Infantry tactics - Suppression|PeripheralMultiplierAtMaximumSuppression" or
 "AI - Infantry tactics - Suppression|ProjectileImpactSuppressionPoints" or
 "AI - Objective coordination|AttackerGarrisonPercent" or
 "AI - Objective coordination|Enabled" or
 "AI - Objective coordination|FlankWidthPercent" or
 "AI - Support coordination - Smoke|ExtraSmokeRequestsEnabled" or
 "AI - Support coordination - Smoke|MinimumTargetDistanceMeters" or
 "AI - Support coordination - Smoke|RequestChance" or
 "AI - Support coordination - Smoke|SquadCooldownSeconds" or
 "AI - Vehicle tactics|DamagedLifeFraction" or
 "AI - Vehicle tactics|Enabled" or
 "AI - Vehicle tactics|HoldPositionAgainstInfantryMeters" or
 "AI - Vehicle tactics|MaximumHullFacingAngleDegrees" or
 "AI - Vehicle tactics|ReverseDistanceMeters" or
 "AI - Vehicle tactics|ReverseDurationSeconds" or
 "AI - Vehicle tactics|StopAndEngageDistanceMeters" or
 "Compatibility - startup|InstallBulletPenetration" or
 "Compatibility - startup|InstallGunfirePatches" or
 "Compatibility - startup|InstallTracerPatches";
}
