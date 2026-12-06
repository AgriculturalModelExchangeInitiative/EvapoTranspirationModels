from datetime import datetime
from math import *
from stics_penman_pkg.psychrometricconstant import model_psychrometricconstant
from stics_penman_pkg.slopesaturationvapourpressure import model_slopesaturationvapourpressure
from stics_penman_pkg.saturationvapourpressuredeficit import model_saturationvapourpressuredeficit
from stics_penman_pkg.latentheatofvaporization import model_latentheatofvaporization
from stics_penman_pkg.extraterrestrialradiation import model_extraterrestrialradiation
from stics_penman_pkg.insolationfraction import model_insolationfraction
from stics_penman_pkg.netradiation import model_netradiation
from stics_penman_pkg.penmanreferenceet import model_penmanreferenceet
def model_sticspenman(float atmosphericPressure,
      float meanTemperature,
      float vapourPressure,
      bool prescribeLatentHeat,
      float latentHeatPrescribed,
      float latitude,
      int dayOfYear,
      float globalRadiation,
      float angstromA,
      float angstromB,
      float albedo,
      float windSpeed):
    cdef float psychrometricConstant
    cdef float slopeVapourPressure
    cdef float saturationDeficit
    cdef float saturationVapourPressure
    cdef float latentHeat
    cdef float extraterrestrialRadiation
    cdef float solarDeclination
    cdef float insolationFraction
    cdef float netLongwaveRadiation
    cdef float netRadiation
    cdef float referenceEvapotranspiration
    psychrometricConstant = model_psychrometricconstant(atmosphericPressure)
    slopeVapourPressure = model_slopesaturationvapourpressure(meanTemperature)
    saturationDeficit, saturationVapourPressure = model_saturationvapourpressuredeficit(meanTemperature,vapourPressure)
    latentHeat = model_latentheatofvaporization(meanTemperature,prescribeLatentHeat,latentHeatPrescribed)
    extraterrestrialRadiation, solarDeclination = model_extraterrestrialradiation(latitude,dayOfYear)
    insolationFraction = model_insolationfraction(globalRadiation,extraterrestrialRadiation,angstromA,angstromB)
    netLongwaveRadiation, netRadiation = model_netradiation(globalRadiation,meanTemperature,vapourPressure,insolationFraction,albedo)
    referenceEvapotranspiration = model_penmanreferenceet(netRadiation,latentHeat,slopeVapourPressure,psychrometricConstant,saturationDeficit,windSpeed)

    return (psychrometricConstant, slopeVapourPressure, saturationDeficit, saturationVapourPressure, latentHeat, extraterrestrialRadiation, solarDeclination, insolationFraction, netLongwaveRadiation, netRadiation, referenceEvapotranspiration)