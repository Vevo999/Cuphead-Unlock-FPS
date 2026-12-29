using System;using System.Linq;using System.Collections.Generic;using Mono.Cecil;using Mono.Cecil.Cil;using Mono.Cecil.Rocks;
namespace CupheadUnlockFPS.Installer{
/// Edits a game assembly that already has the helper merged in.
static class Patcher{
 static ModuleDefinition m;static TypeDefinition H;static int n;
 static MethodReference R(string s)=>H.Methods.Single(x=>x.Name==s);
#if ULTRAWIDE
 static MethodReference W(string s)=>M("CupheadUnlockFPS.Wide",s);
#endif
 static TypeDefinition T(string s)=>m.GetType(s)??throw new Exception("type "+s);
 static MethodDefinition M(string t,string s)=>T(t).Methods.Single(x=>x.Name==s);
 static MethodDefinition Co(string t,string s){var c=T(t).NestedTypes.Where(x=>x.Name.StartsWith("<"+s+">")).ToList();if(c.Count!=1)throw new Exception($"co {t}.{s} {c.Count}");return c[0].Methods.Single(x=>x.Name=="MoveNext");}
 static bool K(Instruction i,float v)=>i.OpCode==OpCodes.Ldc_R4&&Math.Abs((float)i.Operand-v)<1e-5f;
 static void Log(string s){n++;}
 static void Fixed(string t,string s)=>FixedM(Co(t,s),t+"."+s);
 static void FixedM(MethodDefinition d,string nm){ // every "yield return null" becomes a 60 Hz wait
  var b=d.Body;var ins=b.Instructions;int c=0;
  var w=new MethodReference(".ctor",m.TypeSystem.Void,U("UnityEngine.WaitForFixedUpdate")){HasThis=true};
  for(int k=1;k<ins.Count;k++)if(ins[k].OpCode==OpCodes.Stfld&&((FieldReference)ins[k].Operand).Name.Contains("current")&&ins[k-1].OpCode==OpCodes.Ldnull){ins[k-1].OpCode=OpCodes.Newobj;ins[k-1].Operand=w;c++;}
  if(c==0)throw new Exception($"no yields {nm}");Log($"60Hz  {nm} x{c}");}
 static TypeReference U(string f)=>m.GetTypeReferences().First(x=>x.FullName==f);
 // Runs a per-frame method once per 60 Hz step: not at all on some frames, twice on others.
 static void Gate(string t,string s){var d=M(t,s);var calls=Bodies().SelectMany(x=>x.Body.Instructions).Where(i=>i.Operand==d).ToList();
  var o=new MethodDefinition(d.Name,d.Attributes,d.ReturnType){ImplAttributes=d.ImplAttributes};if(d.HasParameters||d.ReturnType.FullName!="System.Void"||d.HasOverrides)throw new Exception($"gate {t}.{s}");
  d.Name=s+"_60Hz";d.Attributes=MethodAttributes.Private|MethodAttributes.HideBySig;d.DeclaringType.Methods.Add(o);foreach(var i in calls)i.Operand=o;
  var v=new VariableDefinition(m.TypeSystem.Int32);o.Body.InitLocals=true;o.Body.Variables.Add(v);var p=o.Body.GetILProcessor();
  var test=p.Create(OpCodes.Ldloc,v);var body=p.Create(OpCodes.Ldarg,o.Body.ThisParameter);
  p.Append(p.Create(OpCodes.Call,R("Ticks")));p.Append(p.Create(OpCodes.Stloc,v));p.Append(p.Create(OpCodes.Br,test));
  p.Append(body);p.Append(p.Create(OpCodes.Call,d));p.Append(p.Create(OpCodes.Ldloc,v));p.Append(p.Create(OpCodes.Ldc_I4,1));p.Append(p.Create(OpCodes.Sub));p.Append(p.Create(OpCodes.Stloc,v));
  p.Append(test);p.Append(p.Create(OpCodes.Ldc_I4,0));p.Append(p.Create(OpCodes.Bgt,body));p.Append(p.Create(OpCodes.Ret));Log($"gate  {t}.{s}");}
 static void Unstep(MethodDefinition d,int expect,float v=1f/24f){int c=0;foreach(var i in d.Body.Instructions)if(K(i,v)){i.OpCode=OpCodes.Call;i.Operand=R("Step");c++;}
  if(c!=expect)throw new Exception($"{d.FullName}: {c} constants, expected {expect}");Log($"step  {d.FullName} x{c}");}
 static void Scale(MethodDefinition d,Func<MethodReference,bool> f,float v){var p=d.Body.GetILProcessor();var c=d.Body.Instructions.Where(i=>i.Operand is MethodReference r&&f(r)).ToList();
  if(c.Count!=1)throw new Exception($"{d.FullName}: {c.Count} calls");p.InsertBefore(c[0],p.Create(OpCodes.Ldc_R4,v));p.InsertBefore(c[0],p.Create(OpCodes.Mul));Log($"scale {d.FullName}");}
 static void Persist(string t,string s){int c=0;foreach(var i in Co(t,s).Body.Instructions)if(i.OpCode==OpCodes.Newobj&&((MethodReference)i.Operand).DeclaringType.Name=="WaitForFrameTimePersistent"){i.OpCode=OpCodes.Call;i.Operand=R("PerFrame");c++;}if(c!=1)throw new Exception(t);Log($"wait  {t}.{s}");}
#if ULTRAWIDE
 // Swaps instructions for calls into the ultrawide code.
 static void Swap(MethodDefinition d,int expect,Func<Instruction,bool> f,string to){int c=0;foreach(var i in d.Body.Instructions)if(f(i)){i.OpCode=OpCodes.Call;i.Operand=W(to);c++;}
  if(c!=expect)throw new Exception($"{d.FullName}: {c} found, expected {expect}");Log($"wide  {d.FullName} x{c}");}
 static bool Calls(Instruction i,string s)=>i.Operand is MethodReference r&&r.Name==s;
 // Passes a value through the ultrawide code, in one method and its coroutine ("*": in the whole class).
 static void Pass(string t,string s,int expect,Func<Instruction,bool> f,string to){int c=0;var y=T(t);
  foreach(var d in y.Methods.Where(x=>s=="*"||x.Name==s).Concat(y.NestedTypes.Where(x=>s=="*"||x.Name.StartsWith("<"+s+">")).SelectMany(x=>x.Methods)).Where(x=>x.HasBody)){var p=d.Body.GetILProcessor();
   foreach(var i in d.Body.Instructions.Where(f).ToList()){p.InsertAfter(i,p.Create(OpCodes.Call,W(to)));c++;}}
  if(c!=expect)throw new Exception($"{t}.{s} {to}: {c} found, expected {expect}");Log($"reach {t}.{s} x{c}");}
 // The same for some of the places only (counted from 0), out of the expected number of them.
 static void PassAt(string t,string s,int expect,Func<Instruction,bool> f,string to,params int[] at){int c=0;Pass(t,s,at.Length,expect,i=>f(i)&&at.Contains(c++),()=>c,to);}
 static void Pass(string t,string s,int take,int all,Func<Instruction,bool> f,Func<int> seen,string to){Pass(t,s,take,f,to);if(seen()!=all)throw new Exception($"{t}.{s} {to}: {seen()} places, expected {all}");}
 // The same with one more number from the object: a field, or a field of a field.
 static void PassWith(string t,string s,int expect,Func<Instruction,bool> f,string to,params string[] path){int c=0;var y=T(t);var d=y.NestedTypes.Any(x=>x.Name.StartsWith("<"+s+">"))?Co(t,s):M(t,s);var p=d.Body.GetILProcessor();
  foreach(var i in d.Body.Instructions.Where(f).ToList()){var at=i;void Add(Instruction x){p.InsertAfter(at,x);at=x;}
   Add(p.Create(OpCodes.Ldarg,d.Body.ThisParameter));TypeDefinition o=d.DeclaringType;var names=path.ToList();
   if(o!=y&&!names[0].StartsWith("<"))names.Insert(0,"$this");
   foreach(var n in names){var g=Up(o).SelectMany(x=>x.Fields).First(x=>x.Name==n||n[0]=='<'&&x.Name.StartsWith(n)||n=="$this"&&x.Name.EndsWith("$this"));Add(p.Create(OpCodes.Ldfld,m.ImportReference(g)));o=g.FieldType.Resolve();}
   Add(p.Create(OpCodes.Call,W(to)));c++;}
  if(c!=expect)throw new Exception($"{t}.{s} {to}: {c} found, expected {expect}");Log($"reach {t}.{s} x{c}");}
 static IEnumerable<TypeDefinition> Up(TypeDefinition t){for(;t!=null&&t.Module==m;t=t.BaseType?.Resolve())yield return t;}
 static bool Gets(Instruction i,string field)=>i.OpCode==OpCodes.Ldfld&&((FieldReference)i.Operand).Name==field;
 static bool KI(Instruction i,int v)=>i.OpCode==OpCodes.Ldc_I4&&(int)i.Operand==v;
 static bool Edge(Instruction i,string side)=>i.Operand is MethodReference r&&r.Name=="get_"+side&&r.DeclaringType.Name=="Level";
#endif
#if ULTRAWIDE
 // Attacks that appear, turn round or disappear at the edge of the 16:9 picture do it at the edge of the wide one (see Edges.cs).
 static void Edges(){
  foreach(var (t,s,x,c) in new[]{("AirplaneLevelBoomerang","move_cr",1025f,1),("AirplaneLevelBoomerang","move_cr",-1025f,1),("ChessPawnLevelPawn","*",850f,1),("ChessRookLevelHazard","move_cr",-740f,1),
   ("ClownLevelClown","SpawnDuck",640f,1),("ClownLevelDucks","move_cr",-840f,1),("ClownLevelCoaster","move_coaster_front_cr",-640f,2),("ClownLevelCoaster","move_coaster_back_cr",640f,1),
   ("ClownLevelHorseshoe","wave_cr",690f,1),("ClownLevelHorseshoe","wave_cr",-690f,1),("ClownLevelHorseshoe","move_to_drop_point_cr",740f,2),("ClownLevelHorseshoe","move_to_drop_point_cr",-740f,2),
   ("DicePalaceDominoLevelBoomerang","fly_right_cr",840f,1),("DicePalaceFlyingHorseLevelMiniHorse","move_cr",740f,1),
   ("DragonLevelCloudPlatform","Awake",640f,1),("DragonLevelCloudPlatform","Awake",-640f,1),("DragonLevelMeteor","moveX_cr",-840f,1),("DragonLevelDragon","leave_cr",500f,1),("DragonLevelDragon","leave_cr",-1300f,1),
   ("FlyingBlimpLevelBlimpLady","SummonEnemy",740f,1),("FlyingBlimpLevelMoonLady","SpawnStar",640f,1),("FlyingCowboyLevelCowboy","spawnBackshotEnemy_cr",740f,1),("FlyingCowboyLevelCowboy","SpawnUFOs",740f,1),("FlyingCowboyLevelMeat","*",690f,2),
   ("FlyingGenieLevelGenie","handle_puff_cr",-740f,1),("FlyingGenieLevelGenie","handle_puff_cr",-540f,1),("FlyingGenieLevelGenie","delete_obelisks_cr",-740f,1),("FlyingGenieLevelGenie","coffin_cr",1140f,1),("FlyingGenieLevelGenieTransform","*",640f,1),
   ("FrogsLevelShortClapBullet","go_cr",640f,1),("OldManLevelOldMan","*",840f,1),("RobotLevelRobotChest","twistyArmsExit_cr",-1248f,1),
   ("RumRunnersLevelBarrel","*",960f,2),("RumRunnersLevelGrub","*",960f,1),("RumRunnersLevelGrub","*",-960f,1),("RumRunnersLevelCopBall","checkToDie_cr",1140f,1),("RumRunnersLevelCopBall","checkToDie_cr",-1140f,1),
   ("SallyStagePlayLevelCherubProjectile","*",-740f,1),("SallyStagePlayLevelCherubProjectile","*",740f,1),("SallyStagePlayLevelSally","*",840f,4),("SallyStagePlayLevelSally","*",-840f,4),("SallyStagePlayLevelWave","move_cr",640f,1),
   ("SallyStagePlayLevelUmbrellaProjectile","check_bounds_cr",630f,1),("SallyStagePlayLevelUmbrellaProjectile","check_bounds_cr",-630f,1),
   ("SnowCultLevelBurstEffect","SpawnEffect",740f,1),("SnowCultLevelBurstEffect","SpawnEffect",-740f,1),("TrainLevelBlindSpecterEyeProjectile","x_cr",-740f,1)})Pass(t,s,c,i=>K(i,x),"OutsideEdge");
  foreach(var (t,s,x,c) in new[]{("BeeLevel","grunts_cr",840,1),("TrainLevel","pumpkins_cr",840,1),("PirateLevelShark","fin_cr",640,1),("PirateLevelShark","fin_cr",-740,1),("SnowCultLevelJackFrost","*",640,1),("SnowCultLevelJackFrost","*",-640,1)})Pass(t,s,c,i=>KI(i,x),"OutsideWhole");
  foreach(var (t,s,l,r) in new[]{("BeeLevelQueenFollower","check_pos_cr",1,1),("ChessQueenLevelLightning","move_cr",1,1),("DevilLevelPitchforkBouncingProjectile","FixedUpdate",1,1),("DevilLevelPitchforkWheelProjectile","main_cr",1,1),
   ("DicePalaceDominoLevelBouncyBall","checkCollisions_cr",1,1),("DicePalaceFlyingHorseLevelHorse","*",0,1),("DragonLevelFireMarcher","move_cr",0,1),("FlowerLevelBoomerang","OnBoomerangStart",1,1),("FlowerLevelSeedBullet","*",1,0),
   ("FlyingBirdLevelSmallBird","leave_cr",1,1),("OldManLevelSpitProjectile","move_cr",2,0),("RobotLevelHelihead","check_sound_cr",0,1),("RobotLevelHelihead","horizontalMovement_cr",0,1),("RobotLevelHelihead","blockade_cr",0,2),
   ("RumRunnersLevelSpider","*",1,2),("SallyStagePlayLevelHeart","wave_cr",1,1),("SaltbakerLevelLime","move_cr",2,2),("SaltbakerLevelDough","jump_cr",1,1),("SaltbakerLevelSugarcube","move_cr",1,1),("SaltbakerLevelSaltbaker","sugarcubes_cr",1,1),
   ("SnowCultLevelPeashot","Move",1,1),("SnowCultLevelQuadShot","*",3,3),("SnowCultLevelSplitShotBullet","FixedUpdate",1,1)}){if(l>0)Pass(t,s,l,i=>Edge(i,"Left"),"OutsideLeft");if(r>0)Pass(t,s,r,i=>Edge(i,"Right"),"OutsideRight");}
  Pass("GraveyardLevelSplitDevilBeam","Create",1,i=>Edge(i,"Width"),"OutsideRight");
  foreach(var (t,s,x) in new[]{("FlyingBirdLevel","enemies_cr","enemyRoot"),("FlyingBlimpLevelMoonLady","SpawnUFO","ufoStartPoint"),("FlyingCowboyLevelCowboy","introBird_cr","birdStartPosition"),("FlyingCowboyLevelCowboy","spawnBirdEnemies_cr","birdStartPosition")})
   Pass(t,s,s=="spawnBirdEnemies_cr"?2:1,i=>Calls(i,"get_position")&&Gets(i.Previous,x),"OutsidePoint");
  Pass("DevilLevelDemon","demonMovement_cr",1,i=>Calls(i,"get_FrontSpawn"),"OutsidePoint");
  PassAt("FlyingCowboyLevelCowboy","SetupDebrisSpawnPoints",7,i=>Calls(i,"get_position")&&Gets(i.Previous,"vacuumSpawnBottom"),"OutsidePoint",1);
  Pass("RumRunnersLevelSpider","*",1,i=>Gets(i,"nextCopPosition"),"OutsidePoint");
  // the ones that wait out of sight before they come back
  PassWith("FlowerLevelBoomerang","boomerangStart_cr",1,i=>Gets(i,"offScreenDelay"),"Sooner","Speed");
  PassWith("DevilLevelDemon","demonMovement_cr",1,i=>Gets(i,"frontWaitTime"),"Sooner","speed");
  PassWith("ClownLevelHorseshoe","move_to_drop_point_cr",1,i=>Gets(i,"DropBulletDelay"),"Sooner","velocityX");
  PassWith("TrainLevelBlindSpecterEyeProjectile","x_cr",2,i=>Gets(i,"x")&&i.Previous.Operand is FieldReference{Name:"time"},"Longer","<start>");
  Pass("SnowCultLevelSplitShotBullet","SpawnProjectiles",2,i=>Gets(i,"spreadAngle"),"Narrower");
  // the clouds and the swings to stand on
  Pass("DragonLevelPlatformManager","spawn_platforms",2,i=>K(i,640f)||K(i,-640f),"OutsideClouds");
  PassAt("ClownLevelClownSwing","swing_cr",2,i=>i.OpCode==OpCodes.Add&&Gets(i.Previous,"swingSpacing"),"SwingFront",0);PassAt("ClownLevelClownSwing","swing_cr",2,i=>i.OpCode==OpCodes.Add&&Gets(i.Previous,"swingSpacing"),"SwingBack",1);
  Pass("ClownLevelClownSwing","swing_cr",1,i=>KI(i,6),"Swings");Pass("ClownLevelClownSwing","swing_cr",2,i=>K(i,640f)||K(i,-640f),"SwingEdge");
  Pass("ClownLevelSwings","move_swing_x_cr",2,i=>K(i,5f),"SwingsBetween");PassAt("ClownLevelSwings","move_swing_x_cr",3,i=>K(i,640f),"SwingEdge",1);PassAt("ClownLevelSwings","move_swing_x_cr",2,i=>K(i,-640f),"SwingEdge",1);
  // Saltbaker's cubes and dough come in on paths that the players have to read
  {var b=M("SaltbakerLevelSugarcube","Init").Body;var p=b.GetILProcessor();var c=b.Instructions.Single(i=>i.OpCode==OpCodes.Stfld&&((FieldReference)i.Operand).Name=="phase");var v=b.Method.Parameters.Single(x=>x.Name=="properties");
   p.InsertBefore(c,p.Create(OpCodes.Ldarg,v));p.InsertBefore(c,p.Create(OpCodes.Ldfld,v.ParameterType.Resolve().Fields.Single(x=>x.Name=="sineWavelength")));p.InsertBefore(c,p.Create(OpCodes.Call,W("WaveStart")));}
  {var b=M("SaltbakerLevelDough","Init").Body;var p=b.GetILProcessor();var f=b.Instructions[0];var a=b.Method.Parameters;foreach(var x in new[]{"startPos","speedX","speedY","gravity"})p.InsertBefore(f,p.Create(OpCodes.Ldarg,a.Single(z=>z.Name==x)));
   p.InsertBefore(f,p.Create(OpCodes.Call,W("JumpStart")));p.InsertBefore(f,p.Create(OpCodes.Starg,a.Single(z=>z.Name=="startPos")));}
  // shots fly on past the invisible walls
  {var b=M("AbstractProjectile","OnCollisionWalls").Body;var p=b.GetILProcessor();var c=b.Instructions.Single(i=>Gets(i,"Walls"));p.InsertAfter(c,p.Create(OpCodes.Call,W("DiesAtWall")));p.InsertAfter(c,p.Create(OpCodes.Ldarg,b.ThisParameter));}
 }
#endif
 static IEnumerable<MethodDefinition> Bodies()=>m.GetTypes().Where(x=>!x.FullName.StartsWith("CupheadUnlockFPS.")).SelectMany(x=>x.Methods).Where(x=>x.HasBody);
 public static bool IsPatched(string file){using(var x=ModuleDefinition.ReadModule(file))return x.GetType("CupheadUnlockFPS.FpsUnlock")!=null;}
 public static int Apply(string managed,string merged,string output){
  n=0;using(var res=new DefaultAssemblyResolver()){res.AddSearchDirectory(managed);
  using(m=ModuleDefinition.ReadModule(merged,new ReaderParameters{AssemblyResolver=res}))return Edit(output);}}
 static int Edit(string output){
  H=T("CupheadUnlockFPS.FpsUnlock");
  foreach(var x in Bodies())x.Body.SimplifyMacros();
  // cap
  int cap=0;foreach(var x in Bodies())foreach(var i in x.Body.Instructions)if(i.Operand is MethodReference r&&r.Name=="set_targetFrameRate"){
   if(i.Previous.OpCode!=OpCodes.Ldc_I4||(int)i.Previous.Operand!=60)throw new Exception("cap");i.Previous.Operand=-1;cap++;Log("uncap "+x.FullName);}
  if(cap!=2)throw new Exception("caps "+cap);
  {var b=M("CupheadStartScene","Awake").Body;b.GetILProcessor().InsertBefore(b.Instructions[0],Instruction.Create(OpCodes.Call,R("Install")));}
  {var b=M("AbstractMonoBehaviour","Awake").Body;var p=b.GetILProcessor();var f=b.Instructions[0];p.InsertBefore(f,p.Create(OpCodes.Ldarg,b.ThisParameter));p.InsertBefore(f,p.Create(OpCodes.Call,R("Register")));}
  // per-frame logic -> original 60 Hz
  foreach(var l in @"AirshipClamLevelBarnacle.move_cr AirshipClamLevelBarnacleParryable.move_cr AirshipCrabLevelGems.move_cr AirshipStorkLevelBaby.jump_cr BatLevelBouncer.move_cr BatLevelCross.move_cr CharmTurret.move_cr
ClownLevelClownHorse.clown_fall_cr ClownLevelClownHorse.horse_death_cr ClownLevelClownHorse.move_to_death_spot_cr DicePalaceChipsLevelChips.chips_die DicePalaceEightBallLevelPoolBall.eight_ball_death_cr DicePalaceRabbitLevelRabbit.kill_orbs_cr
FlyingBirdLevelBird.multiShotGarbage_cr FunhousePlatformingLevelRocket.launch_cr HarbourPlatformingLevelClam.fall_cr HarbourPlatformingLevelOctopus.disable_cr HarbourPlatformingLevelOctopus.end_octopus_cr HarbourPlatformingLevelOctopus.idle_bounce_cr
HarbourPlatformingLevelStarfish.move_cr MountainPlatformingLevelElevatorHandler.move_cr PlayerSuperChaliceBounce.super_cr ClownLevelClown.end_bumper_car_cr ClownLevelClownHelium.death_cr ClownLevelClownHelium.head_death_cr
ClownLevelDogBalloon.move_cr ClownLevelDucks.drop_bomb_cr ClownLevelSwings.rotation_cr DicePalaceBoozeLevel.lamps_cr DicePalaceFlyingMemoryLevelStuffedToy.punishment_cr DicePalacePachinkoLevelPachinko.fire_speed_cr DicePalaceRouletteLevelRoulette.twirl_vary_speed_cr
FlyingBirdLevelEnemyProjectile.go_cr FlyingBlimpLevelBlimpLady.intro_cr FlyingGenieLevelGoop.death_cr FlyingGenieLevelMummy.classic_bounce_cr RobotLevelGem.rotate_cr RobotLevelGemProjectile.speed_cr FlyingMermaidLevelPufferfish.dying_cr FlyingMermaidLevelSkullBubble.dying_cr
GroundHomingMovement.loop_cr MausoleumLevelSineGhost.move_cr OldManLevelPlatformManager.move_platform_cr SallyStagePlayLevelBackgroundHandler.swing_cr SallyStagePlayLevelRose.move_cr SallyStagePlayLevelSally.fall_cr SallyStagePlayLevelShurikenBomb.move_cr
ShopScenePlayer.scaleCoin_cr ShopScenePlayer.cantBuy_cr SlimeLevelTinySlime.move_cr TrainLevelPumpkin.y_cr TreePlatformingLevelBeetle.motion_cr TreePlatformingLevelDragonfly.sine_cr TreePlatformingLevelMosquito.sine_cr CircusPlatformingLevelClouds.change_y_axis AirplaneLevelBackgroundHandler.cloud_loop_cr".Split((char[])null,StringSplitOptions.RemoveEmptyEntries)){var q=l.Split('.');Fixed(q[0],q[1]);}
  {var wb=m.GetTypes().Where(x=>x.FullName.StartsWith("AudioManagerComponent")&&x.Name.Contains("arble")&&x.Name.StartsWith("<")).ToList();if(wb.Count!=2)throw new Exception("warble "+string.Join(",",wb));foreach(var w in wb)FixedM(w.Methods.Single(x=>x.Name=="MoveNext"),w.FullName);}
  foreach(var l in "SpriteDeathParts.Update ShopSceneBuyCoin.Update HouseElderKettlePlayerRun.Update SnowCultLevelWizard.LateUpdate GraveyardLevelPlatformAnimator.LateUpdate SpriteOrderChanger.Update BatLevelBat.VaryingSpeed ClownLevelDucks.VaryingSpeed".Split(' ')){var q=l.Split('.');Gate(q[0],q[1]);}
  // hand-stepped 24/12 fps motion -> every rendered frame
  Unstep(Co("MouseLevelCat","tween_cr"),3);Unstep(Co("CreditsScreen","credits_cr"),3);Unstep(Co("DLCCreditsCutscene","credits_cr"),3);Unstep(M("LightRay","Update"),3);
  Unstep(Co("SallyStagePlayApplauseHandler","slide_cr"),2);Unstep(Co("SallyStagePlayLevelSally","slide_cr"),2);Unstep(Co("FlyingMermaidLevelFloater","loop_cr"),2);
  Unstep(M("ChessBishopLevelCandle","Update"),2);Unstep(Co("AirplaneLevelBulldogPlane","scale_in_cr"),2);Unstep(M("WeaponHomingProjectile","Update"),2);
  var ch=T("SallyStagePlayLevelBackgroundHandler").NestedTypes.SelectMany(x=>x.Methods).Single(x=>x.Name=="MoveNext"&&x.Body.Instructions.Any(i=>i.Operand is FieldReference f&&f.Name=="chandelierStartPosX")&&x.Body.Instructions.Any(i=>K(i,1f/24f)));Unstep(ch,2);
  foreach(var (t,s) in new[]{("WinScreen","rotate_bg_cr"),("FlyingBirdLevelGarbage","not_boot_cr"),("FlowerLevelPollenProjectile","rotate_cr")}){var d=Co(t,s);Unstep(d,2);Scale(d,r=>r.Name=="Rotate",24f/60f);}
  {var d=Co("TreePlatformingLevelButterfly","move_cr");Unstep(d,2,1f/12f);Scale(d,r=>r.Name=="op_Multiply",12f/60f);}
  Persist("FlyingCowboyLevelDebris","squash_cr");Persist("FlyingCowboyLevelBackshot","growBullet");Persist("ChessQueenLevelLionDeathPart","grow_cr");Persist("ChessKnightLevelKnightDeathArmor","grow_cr");Persist("FlyingCowboyLevelRicochetDebris","shadowScale_cr");
#if ULTRAWIDE
  // ultrawide: the fixed 16:9 becomes the widest picture the scene can fill
  foreach(var (t,c,to) in new[]{("UpdateRect",3,"Aspect"),("get_Bounds",1,"Edges"),("CalculateContainsBounds",1,"Edges")}){var d=M("AbstractCupheadCamera",t);var p=d.Body.GetILProcessor();
   foreach(var i in d.Body.Instructions.Where(i=>K(i,16f/9f)).ToList())p.InsertAfter(i,p.Create(OpCodes.Call,W(to)));int k=0;
   foreach(var i in d.Body.Instructions.Where(i=>K(i,16f/9f)).ToList()){i.OpCode=OpCodes.Ldarg;i.Operand=d.Body.ThisParameter;k++;}if(k!=c)throw new Exception($"wide {t} {k}");Log($"wide  {t}");}
  Swap(M("AbstractCupheadGameCamera","Move"),1,i=>Calls(i,"set_position"),"Place");Swap(M("CupheadLevelCamera","SetupCollider"),4,i=>Calls(i,"get_Bounds"),"OriginalBounds");
  // homing shots aim only inside the original view
  foreach(var (t,f) in new[]{("WeaponHomingProjectile","findBestTarget"),("WeaponCrackshotProjectile","findBestTarget"),("WeaponCrackshotExProjectile","findBestTarget"),("PlaneWeaponBombExProjectile","FindTarget"),("PlaneWeaponChalice3WayExProjectile","FindTarget")})
   Swap(M(t,f),2,i=>Calls(i,"ContainsPoint"),"InOriginalView");
  {var b=M("AbstractCupheadCamera","LateUpdate").Body;var p=b.GetILProcessor();var f=b.Instructions.Single(i=>Calls(i,"UpdateRect"));p.InsertAfter(f,p.Create(OpCodes.Call,W("LateUpdate")));p.InsertAfter(f,p.Create(OpCodes.Ldarg,b.ThisParameter));}
  // the invisible walls, and in the same stages the places where attacks turn, land or leave the screen (see Walls.cs)
  foreach(var (t,s) in new[]{("LevelPlayerMotor","ClampToBounds"),("PlanePlayerMotor","ClampPosition"),("PlayerSuperChaliceBounceBall","CheckEdges")})foreach(var side in new[]{"Left","Right"})Pass(t,s,1,i=>Edge(i,side),"Reach"+side);
  foreach(var (t,s,x,c) in new[]{("PirateLevelBarrel","move_cr",-570f,3),("PirateLevelDogFish","*",-1000f,1),("PirateLevelShark","*",-950f,2),
   ("BaronessLevelCandyCorn","MoveAlongX",-640f,1),("BaronessLevelCupcake","BoundaryCheck",-540f,1),("BaronessLevelGumball","move_cr",-640f,1),("BaronessLevelGumball","move_cr",-940f,1),("BaronessLevelJellybeans","*",-640f,1),("BaronessLevelPeppermint","*",-640f,2),("BaronessLevelPlatform","*",-640f,2),
   ("FlyingBirdLevelBirdEgg","Update",-640f,1),("FlyingBirdLevelEnemy","*",-740f,1),("FlyingBirdLevelLaser","*",-740f,1),("FlyingBlimpLevelStars","*",-840f,1),("FlyingBlimpLevelUFO","move_cr",-640f,1),
   ("FlyingCowboyLevelBeans","*",-745f,1),("FlyingCowboyLevelBackshot","waitToShoot_cr",-550f,2),("FlyingGenieLevelGem","*",-640f,1),("FlyingGenieLevelObelisk","*",-840f,1),("FlyingGenieLevelSpawner","*",-640f,2),("DicePalaceFlyingHorseLevelMiniHorse","*",-740f,1),
   ("SlimeLevelTinySlime","move_cr",-640f,1),("SlimeLevelTinySlime","move_cr",640f,1),("SlimeLevelTombstone","*",-500f,3),("SlimeLevelTombstone","*",500f,3),
   ("DicePalaceEightBallLevelEightBall","spawn_balls_cr",-640f,1),("DicePalaceEightBallLevelEightBall","spawn_balls_cr",640f,1),("DicePalaceEightBallLevelPoolBall","check_dying_cr",-840f,1),("DicePalaceEightBallLevelPoolBall","check_dying_cr",840f,1)})Pass(t,s,c,i=>K(i,x),"Reach");
  Pass("PirateLevelBarrel","move_cr",1,i=>K(i,805f),"ReachWidth");
  Pass("SlimeLevelSlime","*",4,i=>i.OpCode==OpCodes.Ldfld&&((FieldReference)i.Operand).Name=="maxX","Reach");
  Pass("FlyingCowboyLevelBackshot","*",3,i=>i.OpCode==OpCodes.Ldsfld&&((FieldReference)i.Operand).Name=="AttackPosition","Reach");
  foreach(var (t,s,side,c) in new[]{("RobotLevelHelihead","check_sound_cr","Left",1),("RobotLevelHelihead","horizontalMovement_cr","Left",1),("RobotLevelOrb","*","Left",1),("FlyingMermaidLevelTurtle","move_cr","Left",1),
   ("FlyingGenieLevelBouncer","OnCollisionWalls","Left",1),("DicePalaceChipsLevelChips","LevelInit","Left",1),("DicePalaceChipsLevelChips","LevelInit","Right",1)})Pass(t,s,c,i=>Edge(i,side),"Reach"+side);
  Pass("FlyingMermaidLevelMermaid","summon_pufferfish_cr",1,i=>Edge(i,"Left"),"ReachSome");
  Edges();
  {var b=M("PlayerScreenEffectController","UpdateToCamera").Body;var p=b.GetILProcessor();var c=b.Instructions.Single(i=>K(i,360f));p.InsertAfter(c.Next,p.Create(OpCodes.Mul));p.InsertAfter(c.Next,p.Create(OpCodes.Call,W("Cover")));}
#endif
  foreach(var x in Bodies())x.Body.OptimizeMacros();
  m.Write(output);return n;
 }}}
