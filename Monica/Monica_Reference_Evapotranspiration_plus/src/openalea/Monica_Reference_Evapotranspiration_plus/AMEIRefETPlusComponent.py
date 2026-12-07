# coding: utf8
from copy import copy
from array import array
from math import *
from typing import *
from datetime import datetime

from Monica_Reference_Evapotranspiration_plus.radiation import model_radiation
from Monica_Reference_Evapotranspiration_plus.netradiation import model_netradiation
from Monica_Reference_Evapotranspiration_plus.saturatedvaporpressure import model_saturatedvaporpressure
from Monica_Reference_Evapotranspiration_plus.saturationvaporpressuredeficit import model_saturationvaporpressuredeficit
from Monica_Reference_Evapotranspiration_plus.referenceevapotranspiration import model_referenceevapotranspiration

#%%CyML Model Begin%%
def model_ameirefetplus(latitude:float,
         global_radiation:float,
         julian_day:int,
         sunshine_hours:float,
         reference_albedo:float,
         height_nn:float,
         max_air_temperature:float,
         min_air_temperature:float,
         relative_humidity:float,
         latent_heat_of_vaporization:float,
         mean_air_temperature:float,
         wind_speed:float,
         wind_speed_height:float,
         stomata_resistance:float):
    """
     - Name: AMEIRefETPlus -Version: 1, -Time step: 1
     - Description:
                 * Title: AMEI ET MONICA reference evapotranspiration model including net radiation and VPD calculation
                 * Authors: Claas Nendel (transcription into Crop2ML by Michael Berg-Mohnicke)
                 * Reference: None
                 * Institution: ZALF e.V.
                 * ExtendedDescription: None
                 * ShortDescription: Calculates the MONICA reference evapotranspiration for AMEI ET exercise
     - inputs:
                 * name: latitude
                               ** description : latitude
                               ** inputtype : parameter
                               ** parametercategory : constant
                               ** datatype : DOUBLE
                               ** max : 90
                               ** min : -90
                               ** default : 0
                               ** unit : degree
                 * name: global_radiation
                               ** description : global radiation
                               ** inputtype : variable
                               ** variablecategory : exogenous
                               ** datatype : DOUBLE
                               ** max : 50
                               ** min : 0
                               ** default : 0
                               ** unit : MJ/m2
                 * name: julian_day
                               ** description : day of year
                               ** inputtype : variable
                               ** variablecategory : exogenous
                               ** datatype : INT
                               ** max : 366
                               ** min : 1
                               ** default : 1
                               ** unit : day
                 * name: sunshine_hours
                               ** description : number of sunshine hours
                               ** inputtype : variable
                               ** variablecategory : exogenous
                               ** datatype : DOUBLE
                               ** max : 24
                               ** min : 0
                               ** default : 0
                               ** unit : h
                 * name: reference_albedo
                               ** description : reference albedo
                               ** inputtype : parameter
                               ** parametercategory : constant
                               ** datatype : DOUBLE
                               ** max : 1
                               ** min : 0
                               ** default : 0
                               ** unit : dimensionless
                 * name: height_nn
                               ** description : height above sea level
                               ** inputtype : parameter
                               ** parametercategory : constant
                               ** datatype : DOUBLE
                               ** max : 9999
                               ** min : -9999
                               ** default : 0
                               ** unit : m
                 * name: max_air_temperature
                               ** description : daily maximum air temperature
                               ** inputtype : variable
                               ** variablecategory : exogenous
                               ** datatype : DOUBLE
                               ** max : 100
                               ** min : -100
                               ** default : 0
                               ** unit : °C
                 * name: min_air_temperature
                               ** description : daily minimum air temperature
                               ** inputtype : variable
                               ** variablecategory : exogenous
                               ** datatype : DOUBLE
                               ** max : 100
                               ** min : -100
                               ** default : 0
                               ** unit : °C
                 * name: relative_humidity
                               ** description : relative humidity
                               ** inputtype : variable
                               ** variablecategory : exogenous
                               ** datatype : DOUBLE
                               ** max : 1
                               ** min : 0
                               ** default : 0
                               ** unit : fraction
                 * name: latent_heat_of_vaporization
                               ** description : latent heat of vaporization lambda (0: MONICA's constants, 0.408 = 1/2.45 and psychrometric constant 0.000665 * pressure)
                               ** inputtype : parameter
                               ** parametercategory : constant
                               ** datatype : DOUBLE
                               ** max : 10
                               ** min : 0
                               ** default : 0
                               ** unit : MJ/kg
                 * name: mean_air_temperature
                               ** description : daily average air temperature
                               ** inputtype : variable
                               ** variablecategory : exogenous
                               ** datatype : DOUBLE
                               ** max : 100
                               ** min : -100
                               ** default : 0
                               ** unit : °C
                 * name: wind_speed
                               ** description : wind speed measured at wind speed height
                               ** inputtype : variable
                               ** variablecategory : exogenous
                               ** datatype : DOUBLE
                               ** max : 9999
                               ** min : 0
                               ** default : 0
                               ** unit : m/s
                 * name: wind_speed_height
                               ** description : height at which the wind speed has been measured
                               ** inputtype : variable
                               ** variablecategory : exogenous
                               ** datatype : DOUBLE
                               ** max : 9999
                               ** min : 0.1
                               ** default : 2
                               ** unit : m
                 * name: stomata_resistance
                               ** description : stomata resistance (FAO default value is 100)
                               ** inputtype : variable
                               ** variablecategory : auxiliary
                               ** datatype : DOUBLE
                               ** max : 10000
                               ** min : 0
                               ** default : 100
                               ** unit : s/m
     - outputs:
                 * name: declination
                               ** description : declination
                               ** variablecategory : auxiliary
                               ** datatype : DOUBLE
                               ** max : 23.45
                               ** min : -23.45
                               ** unit : degree
                 * name: astronomic_daylength
                               ** description : astronomic_daylength
                               ** variablecategory : auxiliary
                               ** datatype : DOUBLE
                               ** max : 24
                               ** min : 0
                               ** unit : h
                 * name: effective_daylength
                               ** description : effective_daylength
                               ** variablecategory : auxiliary
                               ** datatype : DOUBLE
                               ** max : 24
                               ** min : 0
                               ** unit : h
                 * name: photoperiodic_daylength
                               ** description : photoperiodic_daylength
                               ** variablecategory : auxiliary
                               ** datatype : DOUBLE
                               ** max : 24
                               ** min : 0
                               ** unit : h
                 * name: actual_global_radiation
                               ** description : global radiation: the input global_radiation if > 0, otherwise estimated from sunshine_hours and extraterrestrial radiation
                               ** variablecategory : auxiliary
                               ** datatype : DOUBLE
                               ** max : 
                               ** min : 0
                               ** unit : MJ/m2
                 * name: clear_day_radiation
                               ** description : clear_day_radiation
                               ** variablecategory : auxiliary
                               ** datatype : DOUBLE
                               ** max : 
                               ** min : 0
                               ** unit : J/m2
                 * name: overcast_day_radiation
                               ** description : overcast_day_radiation
                               ** variablecategory : auxiliary
                               ** datatype : DOUBLE
                               ** max : 
                               ** min : 0
                               ** unit : J/m2
                 * name: phot_act_radiation_mean
                               ** description : phot_act_radiation_mean
                               ** variablecategory : auxiliary
                               ** datatype : DOUBLE
                               ** max : 
                               ** min : 0
                               ** unit : J/m2
                 * name: reference_evapotranspiration
                               ** description : reference evapotranspiration (ET0)
                               ** variablecategory : auxiliary
                               ** datatype : DOUBLE
                               ** max : 
                               ** min : 0
                               ** unit : mm
    """

    declination:float
    astronomic_daylength:float
    effective_daylength:float
    photoperiodic_daylength:float
    actual_global_radiation:float
    extraterrestrial_radiation:float
    clear_day_radiation:float
    overcast_day_radiation:float
    phot_act_radiation_mean:float
    vapor_pressure:float
    net_radiation:float
    saturated_vapor_pressure:float
    saturation_vapor_pressure_deficit:float
    reference_evapotranspiration:float
    (declination, astronomic_daylength, effective_daylength, photoperiodic_daylength, actual_global_radiation, extraterrestrial_radiation, clear_day_radiation, overcast_day_radiation, phot_act_radiation_mean) = model_radiation(latitude, global_radiation, julian_day, sunshine_hours)
    (saturated_vapor_pressure, vapor_pressure) = model_saturatedvaporpressure(max_air_temperature, min_air_temperature, relative_humidity)
    net_radiation = model_netradiation(height_nn, reference_albedo, actual_global_radiation, max_air_temperature, min_air_temperature, extraterrestrial_radiation, vapor_pressure)
    saturation_vapor_pressure_deficit = model_saturationvaporpressuredeficit(saturated_vapor_pressure, vapor_pressure)
    reference_evapotranspiration = model_referenceevapotranspiration(height_nn, latent_heat_of_vaporization, mean_air_temperature, wind_speed, wind_speed_height, net_radiation, stomata_resistance, saturation_vapor_pressure_deficit)
    return (declination, astronomic_daylength, effective_daylength, photoperiodic_daylength, actual_global_radiation, clear_day_radiation, overcast_day_radiation, phot_act_radiation_mean, reference_evapotranspiration)
#%%CyML Model End%%