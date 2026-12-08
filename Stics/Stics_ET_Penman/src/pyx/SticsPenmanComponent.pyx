from datetime import datetime
from math import *
from Stics_ET_Penman.psychrometricconstant import model_psychrometricconstant
from Stics_ET_Penman.slopesaturationvapourpressure import model_slopesaturationvapourpressure
from Stics_ET_Penman.saturationvapourpressuredeficit import model_saturationvapourpressuredeficit
from Stics_ET_Penman.latentheatofvaporization import model_latentheatofvaporization
from Stics_ET_Penman.extraterrestrialradiation import model_extraterrestrialradiation
from Stics_ET_Penman.insolationfraction import model_insolationfraction
from Stics_ET_Penman.netradiation import model_netradiation
from Stics_ET_Penman.penmanpotentialet import model_penmanpotentialet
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
    cdef float potentialEvapotranspiration
    psychrometricConstant = model_psychrometricconstant(atmosphericPressure)
    slopeVapourPressure = model_slopesaturationvapourpressure(meanTemperature)
    saturationDeficit, saturationVapourPressure = model_saturationvapourpressuredeficit(meanTemperature,vapourPressure)
    latentHeat = model_latentheatofvaporization(meanTemperature,prescribeLatentHeat,latentHeatPrescribed)
    extraterrestrialRadiation, solarDeclination = model_extraterrestrialradiation(latitude,dayOfYear)
    insolationFraction = model_insolationfraction(globalRadiation,extraterrestrialRadiation,angstromA,angstromB)
    netLongwaveRadiation, netRadiation = model_netradiation(globalRadiation,meanTemperature,vapourPressure,insolationFraction,albedo)
    potentialEvapotranspiration = model_penmanpotentialet(netRadiation,latentHeat,slopeVapourPressure,psychrometricConstant,saturationDeficit,windSpeed)

    return (psychrometricConstant, slopeVapourPressure, saturationDeficit, saturationVapourPressure, latentHeat, extraterrestrialRadiation, solarDeclination, insolationFraction, netLongwaveRadiation, netRadiation, potentialEvapotranspiration)