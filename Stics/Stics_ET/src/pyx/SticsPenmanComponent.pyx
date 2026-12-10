from datetime import datetime
from math import *
from Stics_ET.slopesaturationvapourpressure import model_slopesaturationvapourpressure
from Stics_ET.saturationvapourpressuredeficit import model_saturationvapourpressuredeficit
from Stics_ET.psychrometricconstantfromlatentheat import model_psychrometricconstantfromlatentheat
from Stics_ET.extraterrestrialradiation import model_extraterrestrialradiation
from Stics_ET.insolationfraction import model_insolationfraction
from Stics_ET.netradiation import model_netradiation
from Stics_ET.penmanpotentialet import model_penmanpotentialet
def model_sticspenman(float meanTemperature,
      float vapourPressure,
      float latentHeat,
      float latitude,
      int dayOfYear,
      float globalRadiation,
      float angstromA,
      float angstromB,
      float albedo,
      float windSpeed):
    cdef float slopeVapourPressure
    cdef float saturationDeficit
    cdef float saturationVapourPressure
    cdef float psychrometricConstant
    cdef float extraterrestrialRadiation
    cdef float solarDeclination
    cdef float insolationFraction
    cdef float netLongwaveRadiation
    cdef float netRadiation
    cdef float potentialEvapotranspiration
    slopeVapourPressure = model_slopesaturationvapourpressure(meanTemperature)
    saturationDeficit, saturationVapourPressure = model_saturationvapourpressuredeficit(meanTemperature,vapourPressure)
    psychrometricConstant = model_psychrometricconstantfromlatentheat(latentHeat)
    extraterrestrialRadiation, solarDeclination = model_extraterrestrialradiation(latitude,dayOfYear)
    insolationFraction = model_insolationfraction(globalRadiation,extraterrestrialRadiation,angstromA,angstromB)
    netLongwaveRadiation, netRadiation = model_netradiation(globalRadiation,meanTemperature,vapourPressure,insolationFraction,albedo)
    potentialEvapotranspiration = model_penmanpotentialet(netRadiation,latentHeat,slopeVapourPressure,psychrometricConstant,saturationDeficit,windSpeed)

    return (slopeVapourPressure, saturationDeficit, saturationVapourPressure, psychrometricConstant, extraterrestrialRadiation, solarDeclination, insolationFraction, netLongwaveRadiation, netRadiation, potentialEvapotranspiration)