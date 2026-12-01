from datetime import datetime
from math import *
from Monica_Reference_Evapotranspiration_plus.radiation import model_radiation
from Monica_Reference_Evapotranspiration_plus.netradiation import model_netradiation
from Monica_Reference_Evapotranspiration_plus.saturatedvaporpressure import model_saturatedvaporpressure
from Monica_Reference_Evapotranspiration_plus.saturationvaporpressuredeficit import model_saturationvaporpressuredeficit
from Monica_Reference_Evapotranspiration_plus.referenceevapotranspiration import model_referenceevapotranspiration
def model_ameirefetplus(float latitude,
      float global_radiation,
      int julian_day,
      float sunshine_hours,
      float reference_albedo,
      float height_nn,
      float max_air_temperature,
      float min_air_temperature,
      float relative_humidity,
      float latent_heat_of_vaporization,
      float mean_air_temperature,
      float wind_speed,
      float wind_speed_height,
      float stomata_resistance):
    cdef float declination
    cdef float astronomic_daylength
    cdef float effective_daylength
    cdef float photoperiodic_daylength
    cdef float actual_global_radiation
    cdef float extraterrestrial_radiation
    cdef float clear_day_radiation
    cdef float overcast_day_radiation
    cdef float phot_act_radiation_mean
    cdef float vapor_pressure
    cdef float net_radiation
    cdef float saturated_vapor_pressure
    cdef float saturation_vapor_pressure_deficit
    cdef float reference_evapotranspiration
    declination, astronomic_daylength, effective_daylength, photoperiodic_daylength, actual_global_radiation, extraterrestrial_radiation, clear_day_radiation, overcast_day_radiation, phot_act_radiation_mean = model_radiation(latitude,global_radiation,julian_day,sunshine_hours)
    saturated_vapor_pressure, vapor_pressure = model_saturatedvaporpressure(max_air_temperature,min_air_temperature,relative_humidity)
    net_radiation = model_netradiation(height_nn,reference_albedo,actual_global_radiation,max_air_temperature,min_air_temperature,extraterrestrial_radiation,vapor_pressure)
    saturation_vapor_pressure_deficit = model_saturationvaporpressuredeficit(saturated_vapor_pressure,vapor_pressure)
    reference_evapotranspiration = model_referenceevapotranspiration(height_nn,latent_heat_of_vaporization,mean_air_temperature,wind_speed,wind_speed_height,net_radiation,stomata_resistance,saturation_vapor_pressure_deficit)

    return (declination, astronomic_daylength, effective_daylength, photoperiodic_daylength, actual_global_radiation, clear_day_radiation, overcast_day_radiation, phot_act_radiation_mean, reference_evapotranspiration)