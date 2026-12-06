!===============================================================================
! STICS Priestley-Taylor reference evapotranspiration -- standalone module
!
! AgMIP Wheat ET study 2, Phase 1.  Module code: STPTXX
!
! Provenance (STICS source, https://github.com/SticsRPacks / modulostics):
!   stics/src/utilities/climate/calceeq.f90        -> function calceeq
!   stics/src/initializations/iniclim.f90, l. ~466 -> etp_PT_day = eeq * P_alphapt
!   stics/src/utilities/climate/climate_utils.f90  -> function tvar
!
! In STICS this path is selected by the station parameter P_codeetp = 4 (ETP_PT).
! It is also used as a fallback whenever Penman cannot be computed or read
! (missing vapour pressure / wind / ETP in the climate file).
!
! Reference for the net radiation expression:
!   Antonioletti R. & Brisson N. -- latent heat taken as 2.5 MJ kg-1
! Reference for the method:
!   Priestley C.H.B. & Taylor R.J. (1972) Mon. Weather Rev. 100, 81-92
!
! Units follow STICS exactly:
!   temperature            degree C
!   global radiation       MJ m-2 d-1
!   atmospheric pressure   mbar (= hPa)
!   vapour pressure        mbar
!   psychrometric constant mbar degree C-1
!   slope of the sat. vp curve  mbar degree C-1
!   latent heat            MJ kg-1
!   ET                     mm d-1
!
! STICS runs in single precision; this module does the same so that results are
! bit-comparable with the native platform.
!
! Self-contained: no USE statement other than the intrinsic environment module.
!===============================================================================
module stics_priestley_taylor_m
   use, intrinsic :: iso_fortran_env, only: real32
   implicit none
   private

   public :: stics_priestley_taylor
   public :: stics_equilibrium_evaporation
   public :: stics_equilibrium_from_intermediates
   public :: stics_priestley_taylor_from_equilibrium
   public :: stics_saturation_vapour_pressure
   public :: stics_slope_saturation_vapour_pressure
   public :: stics_psychrometric_constant

   integer, parameter :: wp = real32

   !> STICS default albedo used in the Priestley-Taylor net radiation (calceeq.f90).
   real(wp), parameter, public :: STICS_PT_ALBEDO = 0.20_wp

   !> STICS default latent heat of vaporisation, MJ kg-1 (calceeq.f90).
   real(wp), parameter, public :: STICS_PT_LATENT_HEAT = 2.5_wp

   !> Shortwave transmission coefficient of the Antonioletti & Brisson net
   !> radiation relationship (calceeq.f90). Not a STICS parameter.
   real(wp), parameter, public :: STICS_PT_TRANSMISSION = 0.72_wp

   !> Net longwave loss term of the same relationship, MJ m-2 d-1 (calceeq.f90).
   real(wp), parameter, public :: STICS_PT_LONGWAVE = 0.9504_wp

contains

!-------------------------------------------------------------------------------
!> Priestley-Taylor potential (reference) evapotranspiration, mm d-1.
!>
!> Faithful to STICS: tetp = calceeq(tmoy, trg, P_patm) * P_alphapt, clamped
!> to be non-negative (iniclim.f90 emits history message 202 on clamping).
!>
!> albedo and latent_heat are hard-coded in STICS (0.20 and 2.5 MJ kg-1).  They
!> are exposed here as optional arguments so that the AgMIP ET2 sensitivity
!> analysis can vary ALBEDO (0.12, 0.19, 0.23) and lambda (2.45, 2.49, 2.43).
!> Omitting them reproduces the native STICS behaviour.
!-------------------------------------------------------------------------------
   function stics_priestley_taylor(tmoy, trg, P_patm, P_alphapt, &
                                        albedo, latent_heat, &
                                        equilibrium_evaporation, &
                                        net_radiation, slope, gamma) result(tetp)
      !> Mean air temperature of the day, degree C (STICS tmoy)
      real(wp), intent(in) :: tmoy
      !> Global (incident shortwave) radiation, MJ m-2 d-1 (STICS trg)
      real(wp), intent(in) :: trg
      !> Atmospheric pressure, mbar (STICS station parameter P_patm, default 1000)
      real(wp), intent(in) :: P_patm
      !> Priestley-Taylor coefficient (STICS station parameter P_alphapt, default 1.26)
      real(wp), intent(in) :: P_alphapt
      !> Surface albedo, - (default STICS_PT_ALBEDO = 0.20)
      real(wp), intent(in), optional :: albedo
      !> Latent heat of vaporisation, MJ kg-1 (default STICS_PT_LATENT_HEAT = 2.5)
      real(wp), intent(in), optional :: latent_heat
      !> Equilibrium evaporation, mm d-1 (STICS eeq)
      real(wp), intent(out), optional :: equilibrium_evaporation
      !> Net radiation expressed as water depth, mm d-1 (STICS rnet in calceeq)
      real(wp), intent(out), optional :: net_radiation
      !> Slope of the saturation vapour pressure curve, mbar degree C-1 (STICS delt)
      real(wp), intent(out), optional :: slope
      !> Psychrometric constant, mbar degree C-1 (STICS gamma)
      real(wp), intent(out), optional :: gamma
      !> Potential evapotranspiration, mm d-1 (STICS tetp / etp_PT_day)
      real(wp) :: tetp

      real(wp) :: eeq, rnet, delt, gam

      eeq = stics_equilibrium_evaporation(tmoy, trg, P_patm, albedo, latent_heat, &
                                          rnet, delt, gam)

      tetp = stics_priestley_taylor_from_equilibrium(eeq, P_alphapt)

      if (present(equilibrium_evaporation)) equilibrium_evaporation = eeq
      if (present(net_radiation)) net_radiation = rnet
      if (present(slope)) slope = delt
      if (present(gamma)) gamma = gam
   end function stics_priestley_taylor

!-------------------------------------------------------------------------------
!> Equilibrium evaporation eeq, mm d-1.  Verbatim translation of calceeq.f90.
!-------------------------------------------------------------------------------
   function stics_equilibrium_evaporation(t, rg, P_patm, albedo, latent_heat, &
                                               net_radiation, slope, gamma) result(eeq)
      !> Mean air temperature, degree C
      real(wp), intent(in) :: t
      !> Global radiation, MJ m-2 d-1
      real(wp), intent(in) :: rg
      !> Atmospheric pressure, mbar
      real(wp), intent(in) :: P_patm
      !> Surface albedo, - (default 0.20)
      real(wp), intent(in), optional :: albedo
      !> Latent heat of vaporisation, MJ kg-1 (default 2.5)
      real(wp), intent(in), optional :: latent_heat
      real(wp), intent(out), optional :: net_radiation, slope, gamma
      real(wp) :: eeq

      real(wp) :: gam, alb, lambda, delt, rnet

      gam = stics_psychrometric_constant(P_patm)

      alb = STICS_PT_ALBEDO
      if (present(albedo)) alb = albedo

      lambda = STICS_PT_LATENT_HEAT
      if (present(latent_heat)) lambda = latent_heat

      delt = stics_slope_saturation_vapour_pressure(t)

      ! Net radiation in mm, after Antonioletti & Brisson
      rnet = (rg*(1.0_wp - alb)*STICS_PT_TRANSMISSION - STICS_PT_LONGWAVE)/lambda

      eeq = stics_equilibrium_from_intermediates(delt, gam, rnet)

      if (present(net_radiation)) net_radiation = rnet
      if (present(slope)) slope = delt
      if (present(gamma)) gamma = gam
   end function stics_equilibrium_evaporation

!-------------------------------------------------------------------------------
!> Equilibrium evaporation from already-known intermediates, mm d-1.
!>
!> The final combination of calceeq.f90 l. 38 on its own, so that it exists in
!> exactly one place.  stics_equilibrium_evaporation above calls it after
!> deriving the intermediates from the weather; the AgMIP ET2 standardized
!> analysis calls it directly, because there the protocol supplies SLOPE,
!> PSYCON and NETRAD and no intermediate may be recomputed.
!-------------------------------------------------------------------------------
   pure elemental function stics_equilibrium_from_intermediates(slope, gamma, &
                                                net_radiation) result(eeq)
      !> Slope of the saturation vapour pressure curve, mbar degree C-1 (STICS delt)
      real(wp), intent(in) :: slope
      !> Psychrometric constant, mbar degree C-1 (STICS gamma)
      real(wp), intent(in) :: gamma
      !> Net radiation expressed as water depth, mm d-1 (STICS rnet)
      real(wp), intent(in) :: net_radiation
      !> Equilibrium evaporation, mm d-1 (STICS eeq)
      real(wp) :: eeq

      eeq = (slope/(slope + gamma))*net_radiation
   end function stics_equilibrium_from_intermediates

!-------------------------------------------------------------------------------
!> Priestley-Taylor ET from the equilibrium evaporation, mm d-1.
!>
!> iniclim.f90 l. 469 and the clamp at l. 480-483, on their own.
!-------------------------------------------------------------------------------
   pure elemental function stics_priestley_taylor_from_equilibrium(eeq, &
                                                 P_alphapt) result(tetp)
      !> Equilibrium evaporation, mm d-1 (STICS eeq)
      real(wp), intent(in) :: eeq
      !> Priestley-Taylor coefficient (STICS P_alphapt)
      real(wp), intent(in) :: P_alphapt
      !> Potential evapotranspiration, mm d-1 (STICS tetp / etp_PT_day)
      real(wp) :: tetp

      tetp = eeq*P_alphapt
      ! iniclim.f90: "DR 03/05/2013 je comprends pas pourquoi, je borne juste a 0"
      tetp = max(tetp, 0.0_wp)
   end function stics_priestley_taylor_from_equilibrium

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
!> derivative:  delt = tvar(t + 0.5) - tvar(t - 0.5)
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
      real(wp), parameter :: PI = 3.14159265358979323_wp
      real(wp) :: rad_temp
      rad_temp = (t/3.0_wp)*(PI/180.0_wp)
      es = 6.1070_wp*(1.0_wp + sqrt(2.0_wp)*sin(rad_temp))**8.827_wp
   end function stics_saturation_vapour_pressure

end module stics_priestley_taylor_m
