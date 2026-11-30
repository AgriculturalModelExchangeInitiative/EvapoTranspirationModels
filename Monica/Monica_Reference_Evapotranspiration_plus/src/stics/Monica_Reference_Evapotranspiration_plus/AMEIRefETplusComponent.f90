MODULE Ameirefetplusmod
    USE Radiationmod
    USE Netradiationmod
    USE Saturatedvaporpressuremod
    USE Saturationvaporpressuredeficitmod
    USE Referenceevapotranspirationmod
    IMPLICIT NONE
CONTAINS

    SUBROUTINE model_ameirefetplus(latitude, &
        global_radiation, &
        julian_day, &
        sunshine_hours, &
        reference_albedo, &
        height_nn, &
        max_air_temperature, &
        min_air_temperature, &
        relative_humidity, &
        latent_heat_of_vaporization, &
        mean_air_temperature, &
        wind_speed, &
        wind_speed_height, &
        stomata_resistance, &
        declination, &
        astronomic_daylength, &
        effective_daylength, &
        photoperiodic_daylength, &
        actual_global_radiation, &
        clear_day_radiation, &
        overcast_day_radiation, &
        phot_act_radiation_mean, &
        reference_evapotranspiration)
        IMPLICIT NONE
        INTEGER:: i_cyml_r
        REAL, INTENT(IN) :: latitude
        REAL, INTENT(IN) :: global_radiation
        INTEGER, INTENT(IN) :: julian_day
        REAL, INTENT(IN) :: sunshine_hours
        REAL, INTENT(IN) :: reference_albedo
        REAL, INTENT(IN) :: height_nn
        REAL, INTENT(IN) :: max_air_temperature
        REAL, INTENT(IN) :: min_air_temperature
        REAL, INTENT(IN) :: relative_humidity
        REAL, INTENT(IN) :: latent_heat_of_vaporization
        REAL, INTENT(IN) :: mean_air_temperature
        REAL, INTENT(IN) :: wind_speed
        REAL, INTENT(IN) :: wind_speed_height
        REAL, INTENT(IN) :: stomata_resistance
        REAL, INTENT(OUT) :: declination
        REAL, INTENT(OUT) :: astronomic_daylength
        REAL, INTENT(OUT) :: effective_daylength
        REAL, INTENT(OUT) :: photoperiodic_daylength
        REAL, INTENT(OUT) :: actual_global_radiation
        REAL:: extraterrestrial_radiation
        REAL, INTENT(OUT) :: clear_day_radiation
        REAL, INTENT(OUT) :: overcast_day_radiation
        REAL, INTENT(OUT) :: phot_act_radiation_mean
        REAL:: vapor_pressure
        REAL:: net_radiation
        REAL:: saturated_vapor_pressure
        REAL:: saturation_vapor_pressure_deficit
        REAL, INTENT(OUT) :: reference_evapotranspiration
        !- Name: AMEIRefETplus -Version: 1, -Time step: 1
        !- Description:
    !            * Title: AMEI ET MONICA reference evapotranspiration model including net radiation and VPD calculation
    !            * Authors: Claas Nendel (transcription into Crop2ML by Michael Berg-Mohnicke)
    !            * Reference: None
    !            * Institution: ZALF e.V.
    !            * ExtendedDescription: None
    !            * ShortDescription: Calculates the MONICA reference evapotranspiration for AMEI ET exercise
        !- inputs:
    !            * name: latitude
    !                          ** description : latitude
    !                          ** inputtype : parameter
    !                          ** parametercategory : constant
    !                          ** datatype : DOUBLE
    !                          ** max : 90
    !                          ** min : -90
    !                          ** default : 0
    !                          ** unit : degree
    !            * name: global_radiation
    !                          ** description : global radiation
    !                          ** inputtype : variable
    !                          ** variablecategory : exogenous
    !                          ** datatype : DOUBLE
    !                          ** max : 50
    !                          ** min : 0
    !                          ** default : 0
    !                          ** unit : MJ/m2
    !            * name: julian_day
    !                          ** description : day of year
    !                          ** inputtype : variable
    !                          ** variablecategory : exogenous
    !                          ** datatype : INT
    !                          ** max : 366
    !                          ** min : 1
    !                          ** default : 1
    !                          ** unit : day
    !            * name: sunshine_hours
    !                          ** description : number of sunshine hours
    !                          ** inputtype : variable
    !                          ** variablecategory : exogenous
    !                          ** datatype : DOUBLE
    !                          ** max : 24
    !                          ** min : 0
    !                          ** default : 0
    !                          ** unit : h
    !            * name: reference_albedo
    !                          ** description : reference albedo
    !                          ** inputtype : parameter
    !                          ** parametercategory : constant
    !                          ** datatype : DOUBLE
    !                          ** max : 1
    !                          ** min : 0
    !                          ** default : 0
    !                          ** unit : dimensionless
    !            * name: height_nn
    !                          ** description : height above sea level
    !                          ** inputtype : parameter
    !                          ** parametercategory : constant
    !                          ** datatype : DOUBLE
    !                          ** max : 9999
    !                          ** min : -9999
    !                          ** default : 0
    !                          ** unit : m
    !            * name: max_air_temperature
    !                          ** description : daily maximum air temperature
    !                          ** inputtype : variable
    !                          ** variablecategory : exogenous
    !                          ** datatype : DOUBLE
    !                          ** max : 100
    !                          ** min : -100
    !                          ** default : 0
    !                          ** unit : °C
    !            * name: min_air_temperature
    !                          ** description : daily minimum air temperature
    !                          ** inputtype : variable
    !                          ** variablecategory : exogenous
    !                          ** datatype : DOUBLE
    !                          ** max : 100
    !                          ** min : -100
    !                          ** default : 0
    !                          ** unit : °C
    !            * name: relative_humidity
    !                          ** description : relative humidity
    !                          ** inputtype : variable
    !                          ** variablecategory : exogenous
    !                          ** datatype : DOUBLE
    !                          ** max : 1
    !                          ** min : 0
    !                          ** default : 0
    !                          ** unit : fraction
    !            * name: latent_heat_of_vaporization
    !                          ** description : latent heat of vaporization lambda (0: MONICA's constants, 0.408 = 1/2.45 and psychrometric constant 0.000665 * pressure)
    !                          ** inputtype : parameter
    !                          ** parametercategory : constant
    !                          ** datatype : DOUBLE
    !                          ** max : 10
    !                          ** min : 0
    !                          ** default : 0
    !                          ** unit : MJ/kg
    !            * name: mean_air_temperature
    !                          ** description : daily average air temperature
    !                          ** inputtype : variable
    !                          ** variablecategory : exogenous
    !                          ** datatype : DOUBLE
    !                          ** max : 100
    !                          ** min : -100
    !                          ** default : 0
    !                          ** unit : °C
    !            * name: wind_speed
    !                          ** description : wind speed measured at wind speed height
    !                          ** inputtype : variable
    !                          ** variablecategory : exogenous
    !                          ** datatype : DOUBLE
    !                          ** max : 9999
    !                          ** min : 0
    !                          ** default : 0
    !                          ** unit : m/s
    !            * name: wind_speed_height
    !                          ** description : height at which the wind speed has been measured
    !                          ** inputtype : variable
    !                          ** variablecategory : exogenous
    !                          ** datatype : DOUBLE
    !                          ** max : 9999
    !                          ** min : 0.1
    !                          ** default : 2
    !                          ** unit : m
    !            * name: stomata_resistance
    !                          ** description : stomata resistance (FAO default value is 100)
    !                          ** inputtype : variable
    !                          ** variablecategory : auxiliary
    !                          ** datatype : DOUBLE
    !                          ** max : 10000
    !                          ** min : 0
    !                          ** default : 100
    !                          ** unit : s/m
        !- outputs:
    !            * name: declination
    !                          ** description : declination
    !                          ** variablecategory : auxiliary
    !                          ** datatype : DOUBLE
    !                          ** max : 23.45
    !                          ** min : -23.45
    !                          ** unit : degree
    !            * name: astronomic_daylength
    !                          ** description : astronomic_daylength
    !                          ** variablecategory : auxiliary
    !                          ** datatype : DOUBLE
    !                          ** max : 24
    !                          ** min : 0
    !                          ** unit : h
    !            * name: effective_daylength
    !                          ** description : effective_daylength
    !                          ** variablecategory : auxiliary
    !                          ** datatype : DOUBLE
    !                          ** max : 24
    !                          ** min : 0
    !                          ** unit : h
    !            * name: photoperiodic_daylength
    !                          ** description : photoperiodic_daylength
    !                          ** variablecategory : auxiliary
    !                          ** datatype : DOUBLE
    !                          ** max : 24
    !                          ** min : 0
    !                          ** unit : h
    !            * name: actual_global_radiation
    !                          ** description : global radiation: the input global_radiation if > 0, otherwise estimated from sunshine_hours and extraterrestrial radiation
    !                          ** variablecategory : auxiliary
    !                          ** datatype : DOUBLE
    !                          ** max : 
    !                          ** min : 0
    !                          ** unit : MJ/m2
    !            * name: clear_day_radiation
    !                          ** description : clear_day_radiation
    !                          ** variablecategory : auxiliary
    !                          ** datatype : DOUBLE
    !                          ** max : 
    !                          ** min : 0
    !                          ** unit : J/m2
    !            * name: overcast_day_radiation
    !                          ** description : overcast_day_radiation
    !                          ** variablecategory : auxiliary
    !                          ** datatype : DOUBLE
    !                          ** max : 
    !                          ** min : 0
    !                          ** unit : J/m2
    !            * name: phot_act_radiation_mean
    !                          ** description : phot_act_radiation_mean
    !                          ** variablecategory : auxiliary
    !                          ** datatype : DOUBLE
    !                          ** max : 
    !                          ** min : 0
    !                          ** unit : J/m2
    !            * name: reference_evapotranspiration
    !                          ** description : reference evapotranspiration (ET0)
    !                          ** variablecategory : auxiliary
    !                          ** datatype : DOUBLE
    !                          ** max : 
    !                          ** min : 0
    !                          ** unit : mm
        call model_radiation(latitude, global_radiation, julian_day,  &
                sunshine_hours,declination,astronomic_daylength,effective_daylength,photoperiodic_daylength,actual_global_radiation,extraterrestrial_radiation,clear_day_radiation,overcast_day_radiation,phot_act_radiation_mean)
        call model_saturatedvaporpressure(max_air_temperature,  &
                min_air_temperature,  &
                relative_humidity,saturated_vapor_pressure,vapor_pressure)
        call model_netradiation(height_nn, reference_albedo,  &
                actual_global_radiation, max_air_temperature, min_air_temperature,  &
                extraterrestrial_radiation, vapor_pressure,net_radiation)
        call model_saturationvaporpressuredeficit(saturated_vapor_pressure,  &
                vapor_pressure,saturation_vapor_pressure_deficit)
        call model_referenceevapotranspiration(height_nn,  &
                latent_heat_of_vaporization, mean_air_temperature, wind_speed,  &
                wind_speed_height, net_radiation, stomata_resistance,  &
                saturation_vapor_pressure_deficit,reference_evapotranspiration)
    END SUBROUTINE model_ameirefetplus

END MODULE
