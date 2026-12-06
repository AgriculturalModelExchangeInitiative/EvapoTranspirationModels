!===============================================================================
! STICS Penman reference evapotranspiration -- standalone module
!
! AgMIP Wheat ET study 2, Phase 1.  Module code: STPXXX
!
! Provenance (STICS source, https://github.com/SticsRPacks / modulostics):
!   stics/src/utilities/climate/calpenman.f90      -> subroutine calpenman
!   stics/src/initializations/iniclim.f90, l. ~520 -> call site, input guards
!   stics/src/utilities/climate/climate_utils.f90  -> functions tvar, get_dsat, rgex
!   stics/src/utilities/astronomy_utils.f90        -> function decangle
!   stics/src/utilities/declination_tables.f90     -> solar declination
!
! In STICS this path is selected by the station parameter P_codeetp = 2 (ETP_PC,
! "Penman calculated").  With P_codeetp = 1 (ETP_PE) Penman is read from the
! climate file and this module is only used as a fallback.  Net radiation is
! Brunt-type longwave (STICS calls the longwave term Rglo) with a fixed albedo
! of 0.2, and the wind function is the classical Penman (1948) aerodynamic term
! 0.26 * (1 + 0.54 * u2).
!
! Reference: Penman H.L. (1948) Proc. R. Soc. London A 193, 120-145
!
! Units follow STICS exactly:
!   temperature            degree C
!   vapour pressure        mbar (= hPa)
!   global radiation       MJ m-2 d-1
!   atmospheric pressure   mbar
!   wind speed             m s-1, at 2 m
!   latitude               decimal degrees (negative south)
!   latent heat            MJ kg-1
!   ET                     mm d-1
!
! STICS runs in single precision; this module does the same so that results are
! bit-comparable with the native platform.
!
! Self-contained: no USE statement other than the intrinsic environment module.
! The solar declination table of STICS is replaced by the analytical formula
! that generated it (documented in declination_tables.f90), evaluated in double
! precision and rounded to single, which reproduces the tabulated values.
!===============================================================================
module stics_penman_m
   use, intrinsic :: iso_fortran_env, only: real32
   implicit none
   private

   public :: stics_penman
   public :: stics_penman_from_intermediates
   public :: stics_extraterrestrial_radiation
   public :: stics_solar_declination
   public :: stics_saturation_vapour_pressure
   public :: stics_slope_saturation_vapour_pressure
   public :: stics_vapour_pressure_deficit
   public :: stics_psychrometric_constant
   public :: stics_latent_heat
   public :: stics_vapour_pressure_from_tmin
   public :: stics_wind_to_2m

   integer, parameter :: wp = real32
   real(wp), parameter :: PI = 3.14159265358979323_wp

   !> STICS default albedo used in the Penman net radiation (calpenman.f90).
   real(wp), parameter, public :: STICS_PENMAN_ALBEDO = 0.2_wp

   !> Solar constant, W m-2 (climate_utils.f90, variable `irradiance`).
   real(wp), parameter, public :: STICS_SOLAR_CONSTANT = 1370.0_wp

   !> Angstrom coefficients of the insolation fraction (calpenman.f90).
   real(wp), parameter, public :: STICS_ANGSTROM_A = 0.18_wp
   real(wp), parameter, public :: STICS_ANGSTROM_B = 0.62_wp

   real(wp), parameter :: DECL_1(61) = [ &
      -0.4022946553844_wp, &
      -0.4008644967663_wp, &
      -0.3993010546839_wp, &
      -0.3976051091158_wp, &
      -0.3957775053481_wp, &
      -0.3938191526035_wp, &
      -0.3917310225828_wp, &
      -0.3895141479262_wp, &
      -0.3871696205987_wp, &
      -0.3846985902081_wp, &
      -0.3821022622602_wp, &
      -0.3793818963599_wp, &
      -0.3765388043634_wp, &
      -0.3735743484889_wp, &
      -0.3704899393930_wp, &
      -0.3672870342180_wp, &
      -0.3639671346185_wp, &
      -0.3605317847722_wp, &
      -0.3569825693822_wp, &
      -0.3533211116762_wp, &
      -0.3495490714084_wp, &
      -0.3456681428707_wp, &
      -0.3416800529170_wp, &
      -0.3375865590070_wp, &
      -0.3333894472729_wp, &
      -0.3290905306154_wp, &
      -0.3246916468308_wp, &
      -0.3201946567749_wp, &
      -0.3156014425662_wp, &
      -0.3109139058317_wp, &
      -0.3061339659991_wp, &
      -0.3012635586357_wp, &
      -0.2963046338392_wp, &
      -0.2912591546801_wp, &
      -0.2861290956979_wp, &
      -0.2809164414532_wp, &
      -0.2756231851356_wp, &
      -0.2702513272295_wp, &
      -0.2648028742371_wp, &
      -0.2592798374598_wp, &
      -0.2536842318382_wp, &
      -0.2480180748501_wp, &
      -0.2422833854661_wp, &
      -0.2364821831633_wp, &
      -0.2306164869957_wp, &
      -0.2246883147206_wp, &
      -0.2186996819804_wp, &
      -0.2126526015386_wp, &
      -0.2065490825689_wp, &
      -0.2003911299962_wp, &
      -0.1941807438884_wp, &
      -0.1879199188969_wp, &
      -0.1816106437452_wp, &
      -0.1752549007641_wp, &
      -0.1688546654705_wp, &
      -0.1624119061908_wp, &
      -0.1559285837241_wp, &
      -0.1494066510474_wp, &
      -0.1428480530564_wp, &
      -0.1362547263457_wp, &
      -0.1296285990214_wp]

   real(wp), parameter :: DECL_2(61) = [ &
      -0.1229715905486_wp, &
      -0.1162856116297_wp, &
      -0.1095725641132_wp, &
      -0.1028343409301_wp, &
      -0.0960728260578_wp, &
      -0.0892898945085_wp, &
      -0.0824874123417_wp, &
      -0.0756672366982_wp, &
      -0.0688312158550_wp, &
      -0.0619811892990_wp, &
      -0.0551189878180_wp, &
      -0.0482464336082_wp, &
      -0.0413653403964_wp, &
      -0.0344775135746_wp, &
      -0.0275847503476_wp, &
      -0.0206888398904_wp, &
      -0.0137915635152_wp, &
      -0.0068946948459_wp, &
      0.0000000000000_wp, &
      0.0068907622248_wp, &
      0.0137758401596_wp, &
      0.0206534890701_wp, &
      0.0275219709609_wp, &
      0.0343795543790_wp, &
      0.0412245142179_wp, &
      0.0480551315232_wp, &
      0.0548696933015_wp, &
      0.0616664923327_wp, &
      0.0684438269872_wp, &
      0.0752000010499_wp, &
      0.0819333235504_wp, &
      0.0886421086023_wp, &
      0.0953246752515_wp, &
      0.1019793473340_wp, &
      0.1086044533468_wp, &
      0.1151983263292_wp, &
      0.1217593037593_wp, &
      0.1282857274634_wp, &
      0.1347759435419_wp, &
      0.1412283023110_wp, &
      0.1476411582623_wp, &
      0.1540128700399_wp, &
      0.1603418004379_wp, &
      0.1666263164174_wp, &
      0.1728647891445_wp, &
      0.1790555940516_wp, &
      0.1851971109199_wp, &
      0.1912877239874_wp, &
      0.1973258220805_wp, &
      0.2033097987714_wp, &
      0.2092380525621_wp, &
      0.2151089870950_wp, &
      0.2209210113912_wp, &
      0.2266725401178_wp, &
      0.2323619938832_wp, &
      0.2379877995634_wp, &
      0.2435483906567_wp, &
      0.2490422076706_wp, &
      0.2544676985386_wp, &
      0.2598233190684_wp, &
      0.2651075334225_wp]

   real(wp), parameter :: DECL_3(61) = [ &
      0.2703188146289_wp, &
      0.2754556451255_wp, &
      0.2805165173345_wp, &
      0.2854999342694_wp, &
      0.2904044101738_wp, &
      0.2952284711902_wp, &
      0.2999706560606_wp, &
      0.3046295168566_wp, &
      0.3092036197396_wp, &
      0.3136915457495_wp, &
      0.3180918916208_wp, &
      0.3224032706266_wp, &
      0.3266243134469_wp, &
      0.3307536690627_wp, &
      0.3347900056716_wp, &
      0.3387320116257_wp, &
      0.3425783963887_wp, &
      0.3463278915110_wp, &
      0.3499792516199_wp, &
      0.3535312554246_wp, &
      0.3569827067313_wp, &
      0.3603324354687_wp, &
      0.3635792987185_wp, &
      0.3667221817514_wp, &
      0.3697599990630_wp, &
      0.3726916954092_wp, &
      0.3755162468365_wp, &
      0.3782326617052_wp, &
      0.3808399817017_wp, &
      0.3833372828385_wp, &
      0.3857236764359_wp, &
      0.3879983100854_wp, &
      0.3901603685896_wp, &
      0.3922090748761_wp, &
      0.3941436908826_wp, &
      0.3959635184095_wp, &
      0.3976678999372_wp, &
      0.3992562194062_wp, &
      0.4007279029551_wp, &
      0.4020824196156_wp, &
      0.4033192819612_wp, &
      0.4044380467067_wp, &
      0.4054383152571_wp, &
      0.4063197342032_wp, &
      0.4070819957619_wp, &
      0.4077248381595_wp, &
      0.4082480459569_wp, &
      0.4086514503144_wp, &
      0.4089349291962_wp, &
      0.4090984075128_wp, &
      0.4091418572009_wp, &
      0.4090652972408_wp, &
      0.4088687936103_wp, &
      0.4085524591768_wp, &
      0.4081164535258_wp, &
      0.4075609827282_wp, &
      0.4068862990469_wp, &
      0.4060927005824_wp, &
      0.4051805308613_wp, &
      0.4041501783666_wp, &
      0.4030020760132_wp]

   real(wp), parameter :: DECL_4(61) = [ &
      0.4017367005701_wp, &
      0.4003545720315_wp, &
      0.3988562529384_wp, &
      0.3972423476549_wp, &
      0.3955135015998_wp, &
      0.3936704004373_wp, &
      0.3917137692301_wp, &
      0.3896443715568_wp, &
      0.3874630085967_wp, &
      0.3851705181867_wp, &
      0.3827677738509_wp, &
      0.3802556838080_wp, &
      0.3776351899595_wp, &
      0.3749072668602_wp, &
      0.3720729206764_wp, &
      0.3691331881336_wp, &
      0.3660891354568_wp, &
      0.3629418573066_wp, &
      0.3596924757144_wp, &
      0.3563421390190_wp, &
      0.3528920208074_wp, &
      0.3493433188626_wp, &
      0.3456972541210_wp, &
      0.3419550696421_wp, &
      0.3381180295914_wp, &
      0.3341874182406_wp, &
      0.3301645389859_wp, &
      0.3260507133864_wp, &
      0.3218472802247_wp, &
      0.3175555945915_wp, &
      0.3131770269942_wp, &
      0.3087129624937_wp, &
      0.3041647998669_wp, &
      0.2995339507999_wp, &
      0.2948218391093_wp, &
      0.2900298999946_wp, &
      0.2851595793221_wp, &
      0.2802123329397_wp, &
      0.2751896260247_wp, &
      0.2700929324634_wp, &
      0.2649237342637_wp, &
      0.2596835210007_wp, &
      0.2543737892946_wp, &
      0.2489960423221_wp, &
      0.2435517893598_wp, &
      0.2380425453600_wp, &
      0.2324698305591_wp, &
      0.2268351701175_wp, &
      0.2211400937899_wp, &
      0.2153861356278_wp, &
      0.2095748337109_wp, &
      0.2037077299088_wp, &
      0.1977863696711_wp, &
      0.1918123018465_wp, &
      0.1857870785280_wp, &
      0.1797122549266_wp, &
      0.1735893892691_wp, &
      0.1674200427222_wp, &
      0.1612057793406_wp, &
      0.1549481660381_wp, &
      0.1486487725812_wp]

   real(wp), parameter :: DECL_5(61) = [ &
      0.1423091716049_wp, &
      0.1359309386485_wp, &
      0.1295156522114_wp, &
      0.1230648938277_wp, &
      0.1165802481588_wp, &
      0.1100633031023_wp, &
      0.1035156499178_wp, &
      0.0969388833670_wp, &
      0.0903346018681_wp, &
      0.0837044076632_wp, &
      0.0770499069977_wp, &
      0.0703727103106_wp, &
      0.0636744324359_wp, &
      0.0569566928117_wp, &
      0.0502211156984_wp, &
      0.0434693304039_wp, &
      0.0367029715142_wp, &
      0.0299236791303_wp, &
      0.0231330991081_wp, &
      0.0163328833017_wp, &
      0.0095246898089_wp, &
      0.0027101832173_wp, &
      -0.0041089651498_wp, &
      -0.0109310769883_wp, &
      -0.0177544667711_wp, &
      -0.0245774415091_wp, &
      -0.0313983005170_wp, &
      -0.0382153351845_wp, &
      -0.0450268287550_wp, &
      -0.0518310561122_wp, &
      -0.0586262835761_wp, &
      -0.0654107687096_wp, &
      -0.0721827601374_wp, &
      -0.0789404973781_wp, &
      -0.0856822106903_wp, &
      -0.0924061209353_wp, &
      -0.0991104394571_wp, &
      -0.1057933679812_wp, &
      -0.1124530985331_wp, &
      -0.1190878133790_wp, &
      -0.1256956849899_wp, &
      -0.1322748760300_wp, &
      -0.1388235393713_wp, &
      -0.1453398181368_wp, &
      -0.1518218457723_wp, &
      -0.1582677461502_wp, &
      -0.1646756337049_wp, &
      -0.1710436136038_wp, &
      -0.1773697819535_wp, &
      -0.1836522260437_wp, &
      -0.1898890246312_wp, &
      -0.1960782482639_wp, &
      -0.2022179596483_wp, &
      -0.2083062140602_wp, &
      -0.2143410598026_wp, &
      -0.2203205387096_wp, &
      -0.2262426867003_wp, &
      -0.2321055343820_wp, &
      -0.2379071077063_wp, &
      -0.2436454286769_wp, &
      -0.2493185161131_wp]

   real(wp), parameter :: DECL_6(61) = [ &
      -0.2549243864671_wp, &
      -0.2604610546993_wp, &
      -0.2659265352095_wp, &
      -0.2713188428274_wp, &
      -0.2766359938605_wp, &
      -0.2818760072024_wp, &
      -0.2870369054990_wp, &
      -0.2921167163759_wp, &
      -0.2971134737232_wp, &
      -0.3020252190408_wp, &
      -0.3068500028411_wp, &
      -0.3115858861095_wp, &
      -0.3162309418214_wp, &
      -0.3207832565138_wp, &
      -0.3252409319107_wp, &
      -0.3296020865997_wp, &
      -0.3338648577577_wp, &
      -0.3380274029227_wp, &
      -0.3420879018102_wp, &
      -0.3460445581690_wp, &
      -0.3498956016748_wp, &
      -0.3536392898556_wp, &
      -0.3572739100476_wp, &
      -0.3607977813736_wp, &
      -0.3642092567425_wp, &
      -0.3675067248623_wp, &
      -0.3706886122627_wp, &
      -0.3737533853203_wp, &
      -0.3766995522827_wp, &
      -0.3795256652826_wp, &
      -0.3822303223383_wp, &
      -0.3848121693316_wp, &
      -0.3872699019590_wp, &
      -0.3896022676473_wp, &
      -0.3918080674285_wp, &
      -0.3938861577657_wp, &
      -0.3958354523250_wp, &
      -0.3976549236845_wp, &
      -0.3993436049759_wp, &
      -0.4009005914510_wp, &
      -0.4023250419664_wp, &
      -0.4036161803818_wp, &
      -0.4047732968647_wp, &
      -0.4057957490966_wp, &
      -0.4066829633758_wp, &
      -0.4074344356112_wp, &
      -0.4080497322036_wp, &
      -0.4085284908108_wp, &
      -0.4088704209918_wp, &
      -0.4090753047286_wp, &
      -0.4091429968234_wp, &
      -0.4090734251677_wp, &
      -0.4088665908844_wp, &
      -0.4085225683408_wp, &
      -0.4080415050332_wp, &
      -0.4074236213430_wp, &
      -0.4066692101666_wp, &
      -0.4057786364197_wp, &
      -0.4047523364192_wp, &
      -0.4035908171449_wp, &
      -0.4022946553844_wp]

   !> Solar declination for each day of year, radians.
   real(wp), parameter :: PRECOMPUTED_DECLINATIONS(366) = &
      [DECL_1, DECL_2, DECL_3, DECL_4, DECL_5, DECL_6]

contains

!-------------------------------------------------------------------------------
!> Penman potential (reference) evapotranspiration, mm d-1.
!> Verbatim translation of calpenman.f90.
!>
!> The STICS date argument is replaced by the day of year, which is all that
!> the extraterrestrial radiation needs.
!>
!> albedo is hard-coded to 0.2 in STICS and the latent heat is a function of
!> temperature.  Both are exposed as optional arguments so that the AgMIP ET2
!> sensitivity analysis can vary ALBEDO (0.12, 0.19, 0.23) and lambda
!> (2.45, 2.49, 2.43).  Omitting them reproduces the native STICS behaviour.
!> ALPHA does not enter the Penman formulation, so its three levels give
!> identical results for this module.
!-------------------------------------------------------------------------------
   function stics_penman(doy, P_patm, tmoy, tpm, trg, P_latitude, tvent2m, &
                              albedo, latent_heat, &
                              longwave_radiation, net_radiation, &
                              extraterrestrial_radiation, insolation_fraction, &
                              slope, gamma, saturation_deficit) result(etpp)
      !> Day of year, 1 to 366
      integer, intent(in) :: doy
      !> Atmospheric pressure, mbar (STICS station parameter P_patm, default 1000)
      real(wp), intent(in) :: P_patm
      !> Mean air temperature of the day, degree C (STICS tmoy)
      real(wp), intent(in) :: tmoy
      !> Vapour pressure in air, mbar (STICS tpm).  See stics_vapour_pressure_from_tmin
      !> for the STICS substitute when air humidity is missing.
      real(wp), intent(in) :: tpm
      !> Global (incident shortwave) radiation, MJ m-2 d-1 (STICS trg)
      real(wp), intent(in) :: trg
      !> Latitude, decimal degrees (STICS station parameter P_latitude)
      real(wp), intent(in) :: P_latitude
      !> Wind speed at 2 m, m s-1 (STICS local variable tvent2m)
      real(wp), intent(in) :: tvent2m
      !> Surface albedo, - (default STICS_PENMAN_ALBEDO = 0.2)
      real(wp), intent(in), optional :: albedo
      !> Latent heat of vaporisation, MJ kg-1 (default stics_latent_heat(tmoy))
      real(wp), intent(in), optional :: latent_heat
      !> Net outgoing longwave radiation, MJ m-2 d-1 (STICS Rglo)
      real(wp), intent(out), optional :: longwave_radiation
      !> Net radiation, MJ m-2 d-1 (STICS rnetpen)
      real(wp), intent(out), optional :: net_radiation
      !> Extraterrestrial radiation, MJ m-2 d-1 (STICS rgex)
      real(wp), intent(out), optional :: extraterrestrial_radiation
      !> Relative insolation fraction, - (STICS fracinsol)
      real(wp), intent(out), optional :: insolation_fraction
      !> Slope of the saturation vapour pressure curve, mbar degree C-1 (STICS deltat)
      real(wp), intent(out), optional :: slope
      !> Psychrometric constant, mbar degree C-1 (STICS gamma)
      real(wp), intent(out), optional :: gamma
      !> Saturation deficit, mbar (STICS dsat)
      real(wp), intent(out), optional :: saturation_deficit
      !> Potential evapotranspiration, mm d-1 (STICS etpp)
      real(wp) :: etpp

      real(wp) :: gam, deltat, dsat, L, alb
      real(wp) :: rge, fracinsol, Rglo, rnetpen

      gam = stics_psychrometric_constant(P_patm)

      deltat = stics_slope_saturation_vapour_pressure(tmoy)

      dsat = stics_vapour_pressure_deficit(tmoy, tpm)

      L = stics_latent_heat(tmoy)
      if (present(latent_heat)) L = latent_heat

      alb = STICS_PENMAN_ALBEDO
      if (present(albedo)) alb = albedo

      rge = stics_extraterrestrial_radiation(P_latitude, doy)

      fracinsol = (trg/rge - STICS_ANGSTROM_A)/STICS_ANGSTROM_B
      fracinsol = max(fracinsol, 0.0_wp)
      fracinsol = min(fracinsol, 1.0_wp)

      ! Brunt-type net longwave loss, MJ m-2 d-1
      Rglo = 4.9e-9_wp*(((tmoy + 273.16_wp)**4)*(0.1_wp + 0.9_wp*fracinsol) &
                        *(0.56_wp - 0.08_wp*sqrt(tpm)))

      rnetpen = (1.0_wp - alb)*trg - Rglo

      etpp = stics_penman_from_intermediates(rnetpen, L, deltat, gam, dsat, tvent2m)

      if (present(longwave_radiation)) longwave_radiation = Rglo
      if (present(net_radiation)) net_radiation = rnetpen
      if (present(extraterrestrial_radiation)) extraterrestrial_radiation = rge
      if (present(insolation_fraction)) insolation_fraction = fracinsol
      if (present(slope)) slope = deltat
      if (present(gamma)) gamma = gam
      if (present(saturation_deficit)) saturation_deficit = dsat
   end function stics_penman

!-------------------------------------------------------------------------------
!> Penman ET from already-known intermediates, mm d-1.
!>
!> The final combination of calpenman.f90 l. 71 and its clamp at l. 73, on their
!> own, so that the equation exists in exactly one place.  stics_penman above
!> calls it after deriving the intermediates from the weather; the AgMIP ET2
!> standardized analysis calls it directly, because there the protocol supplies
!> NETRAD, SLOPE, PSYCON and VPD and no intermediate may be recomputed.
!-------------------------------------------------------------------------------
   pure elemental function stics_penman_from_intermediates(net_radiation, &
                 latent_heat, slope, gamma, saturation_deficit, &
                 tvent2m) result(etpp)
      !> Net radiation, MJ m-2 d-1 (STICS rnetpen)
      real(wp), intent(in) :: net_radiation
      !> Latent heat of vaporisation, MJ kg-1 (STICS L)
      real(wp), intent(in) :: latent_heat
      !> Slope of the saturation vapour pressure curve, mbar degree C-1 (STICS deltat)
      real(wp), intent(in) :: slope
      !> Psychrometric constant, mbar degree C-1 (STICS gamma)
      real(wp), intent(in) :: gamma
      !> Saturation deficit, mbar (STICS dsat)
      real(wp), intent(in) :: saturation_deficit
      !> Wind speed at 2 m, m s-1 (STICS tvent2m)
      real(wp), intent(in) :: tvent2m
      !> Potential evapotranspiration, mm d-1 (STICS etpp)
      real(wp) :: etpp

      etpp = net_radiation/latent_heat*slope/(slope + gamma) &
             + (gamma/(slope + gamma))*(0.26_wp*(1.0_wp + 0.54_wp*tvent2m)) &
               *saturation_deficit

      etpp = max(etpp, 0.0_wp)
   end function stics_penman_from_intermediates

!-------------------------------------------------------------------------------
!> Latent heat of vaporisation of water, MJ kg-1, as a function of temperature.
!> STICS: L = (2500840 - 2358.6 * tmoy) * 1e-6   (calpenman.f90)
!-------------------------------------------------------------------------------
   pure elemental function stics_latent_heat(tmoy) result(L)
      real(wp), intent(in) :: tmoy
      real(wp) :: L
      L = (2500840.0_wp - 2358.6_wp*tmoy)*1.0e-6_wp
   end function stics_latent_heat

!-------------------------------------------------------------------------------
!> Psychrometric constant, mbar degree C-1.  gamma = 0.65 * P_patm / 1000
!-------------------------------------------------------------------------------
   pure elemental function stics_psychrometric_constant(P_patm) result(gamma)
      real(wp), intent(in) :: P_patm
      real(wp) :: gamma
      gamma = 0.65_wp*P_patm/1000.0_wp
   end function stics_psychrometric_constant

!-------------------------------------------------------------------------------
!> Slope of the saturation vapour pressure curve, mbar degree C-1.
!> STICS takes a finite difference over 1 degree C rather than the analytical
!> derivative:  deltat = tvar(tmoy + 0.5) - tvar(tmoy - 0.5)
!-------------------------------------------------------------------------------
   pure elemental function stics_slope_saturation_vapour_pressure(t) result(delt)
      real(wp), intent(in) :: t
      real(wp) :: delt
      delt = stics_saturation_vapour_pressure(t + 0.5_wp) &
             - stics_saturation_vapour_pressure(t - 0.5_wp)
   end function stics_slope_saturation_vapour_pressure

!-------------------------------------------------------------------------------
!> Saturation vapour pressure of water, mbar, at temperature t (degree C).
!> STICS function tvar (climate_utils.f90), empirical formula from
!>   Alt, Jean (1978) "Formules empiriques pour la Pression de saturation de la
!>   Vapeur d'eau", INRA.
!-------------------------------------------------------------------------------
   pure elemental function stics_saturation_vapour_pressure(t) result(es)
      real(wp), intent(in) :: t
      real(wp) :: es
      real(wp) :: rad_temp
      rad_temp = (t/3.0_wp)*(PI/180.0_wp)
      es = 6.1070_wp*(1.0_wp + sqrt(2.0_wp)*sin(rad_temp))**8.827_wp
   end function stics_saturation_vapour_pressure

!-------------------------------------------------------------------------------
!> Vapour pressure deficit, mbar.  STICS function get_dsat (climate_utils.f90):
!> dsat = max(0, tvar(t) - vapour_pressure)
!-------------------------------------------------------------------------------
   pure elemental function stics_vapour_pressure_deficit(t, vapour_pressure) result(dsat)
      real(wp), intent(in) :: t, vapour_pressure
      real(wp) :: dsat
      dsat = max(0.0_wp, stics_saturation_vapour_pressure(t) - vapour_pressure)
   end function stics_vapour_pressure_deficit

!-------------------------------------------------------------------------------
!> STICS substitute for a missing air vapour pressure (iniclim.f90, l. ~305):
!> when tpm <= 0, tpm = tvar(tmin - P_corecTrosee), i.e. the dew point is taken
!> as tmin lowered by the station parameter P_corecTrosee (degree C, often 0).
!-------------------------------------------------------------------------------
   pure elemental function stics_vapour_pressure_from_tmin(tmin, P_corecTrosee) result(tpm)
      real(wp), intent(in) :: tmin
      real(wp), intent(in) :: P_corecTrosee
      real(wp) :: tpm
      tpm = stics_saturation_vapour_pressure(tmin - P_corecTrosee)
   end function stics_vapour_pressure_from_tmin

!-------------------------------------------------------------------------------
!> Logarithmic reduction of wind speed from the measurement height P_zr to 2 m,
!> over a roughness length of 0.01 m (iniclim.f90, l. ~330, corrected 18/04/2018):
!>   u2 = u(zr) * log(2.0/0.01) / log(P_zr/0.01)
!>
!> IMPORTANT -- in STICS this conversion is NOT applied to the wind speed that
!> reaches calpenman: iniclim.f90 copies tvent into the local tvent2m *before*
!> rescaling tvent, so Penman is driven by the wind speed as measured at P_zr.
!> The converted value is used by the Shuttleworth-Wallace path instead.  This
!> module therefore takes the 2 m wind as an argument and leaves the choice to
!> the caller; see README.md.
!-------------------------------------------------------------------------------
   pure elemental function stics_wind_to_2m(tvent, P_zr) result(u2)
      real(wp), intent(in) :: tvent
      real(wp), intent(in) :: P_zr
      real(wp) :: u2
      if (P_zr > 2.0_wp) then
         u2 = tvent*log(2.0_wp/0.01_wp)/log(P_zr/0.01_wp)
      else
         u2 = tvent
      end if
   end function stics_wind_to_2m

!-------------------------------------------------------------------------------
!> Extraterrestrial radiation, MJ m-2 d-1.  STICS function rgex
!> (climate_utils.f90), after
!>   Varlet-Grancher C., Bonhomme R., Sinoquet H. (eds.) Crop Structure and
!>   Light Microclimate. Paris: INRA, 1993, 518 p.
!> Translated branch for branch, including the degenerate cases.
!-------------------------------------------------------------------------------
   pure function stics_extraterrestrial_radiation(latitude, doy) result(val)
      !> Latitude, decimal degrees
      real(wp), intent(in) :: latitude
      !> Day of year, 1 to 366
      integer, intent(in) :: doy
      real(wp) :: val

      real(wp), parameter :: EARTH_VELOCITY = 2.0_wp*PI/365.0_wp
      real(wp) :: z, x, y, solar, a, u

      z = stics_solar_declination(doy)

      ! x = sine of the solar declination angle
      x = sin(z)
      y = sin(latitude*(PI/180.0_wp))

      solar = STICS_SOLAR_CONSTANT*3600.0_wp*24.0_wp/PI
      a = -x*y/sqrt((1.0_wp - x**2)*(1.0_wp - y**2))
      if (a >= 1.0_wp) then
         val = 0.0_wp
         return
      end if

      val = 0.0_wp*x

      if (a < 0.0_wp) then
         val = PI
         if (a + 1.0_wp < 0.0_wp) a = -1.0_wp
         u = sqrt(1.0_wp - a**2)/a
         val = x*y*(val + atan(u) - u)
      end if

      if (abs(a) < 1.0e-8_wp) then
         if (abs(x) < 1.0e-8_wp) then
            val = sqrt(1.0_wp - y**2)
         else
            val = sqrt(1.0_wp - x**2)
         end if
      end if

      if (a > 0.0_wp) then
         u = sqrt(1.0_wp - a**2)/a
         val = x*y*(val + atan(u) - u)
      end if

      ! 0.033 is a value obtained by observation
      val = solar*(1.0_wp + (0.033_wp*cos(EARTH_VELOCITY*real(doy, wp))))*val*1.0e-6_wp
   end function stics_extraterrestrial_radiation

!-------------------------------------------------------------------------------
!> Solar declination, radians, for a given day of year.
!>
!> Copied verbatim from the STICS pre-computed table
!> (stics/src/utilities/declination_tables.f90), so that this module returns
!> bit-identical values to the native platform.  STICS documents the table as
!> having been generated with
!>   theta1 = 2 * pi * (day - MARCH_EQUINOX) / 365
!>   theta2 = 0.034 * (sin(2 * pi * day / 365) - sin(2 * pi * MARCH_EQUINOX / 365))
!>   declination = asin(0.3978 * sin(theta1 + theta2))
!> with MARCH_EQUINOX = 80 (21 March).  Re-evaluating that formula reproduces
!> the table only to about 2.5e-5 rad, which is why the table itself is carried
!> here rather than the formula.
!>
!> Reference:
!>   Varlet-Grancher C., Bonhomme R., Sinoquet H. (eds.) Crop Structure and
!>   Light Microclimate: Characterization and Applications. Paris: INRA, 1993.
!-------------------------------------------------------------------------------
   pure function stics_solar_declination(doy) result(decl)
      !> Day of year, 1 to 366
      integer, intent(in) :: doy
      real(wp) :: decl


      decl = PRECOMPUTED_DECLINATIONS(doy)
   end function stics_solar_declination

end module stics_penman_m
