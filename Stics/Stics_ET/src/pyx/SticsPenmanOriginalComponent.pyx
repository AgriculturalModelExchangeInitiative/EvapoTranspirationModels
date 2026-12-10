from datetime import datetime
from math import *
from Stics_ET.psychrometricconstant import model_psychrometricconstant
from Stics_ET.latentheatofvaporization import model_latentheatofvaporization
from Stics_ET.slopesaturationvapourpressure import model_slopesaturationvapourpressure
from Stics_ET.saturationvapourpressuredeficit import model_saturationvapourpressuredeficit
from Stics_ET.extraterrestrialradiation import model_extraterrestrialradiation
from Stics_ET.insolationfraction import model_insolationfraction
from Stics_ET.netradiation import model_netradiation
from Stics_ET.penmanpotentialet import model_penmanpotentialet
def model_sticspenmanoriginal(float atmosphericPressure,
      float meanTemperature,
      bool prescribeLatentHeat,
      float latentHeatPrescribed,
      float vapourPressure,
      float latitude,
      int dayOfYear,
      float globalRadiation,
      float angstromA,
      float angstromB,
      float albedo,
      float windSpeed):
    cdef float psychrometricConstant
    cdef float latentHeat
    cdef float slopeVapourPressure
    cdef float saturationDeficit
    cdef float saturationVapourPressure
    cdef float extraterrestrialRadiation
    cdef float solarDeclination
    cdef float insolationFraction
    cdef float netLongwaveRadiation
    cdef float netRadiation
    cdef float potentialEvapotranspiration
    psychrometricConstant = model_psychrometricconstant(atmosphericPressure)
    latentHeat = model_latentheatofvaporization(meanTemperature,prescribeLatentHeat,latentHeatPrescribed)
    slopeVapourPressure = model_slopesaturationvapourpressure(meanTemperature)
    saturationDeficit, saturationVapourPressure = model_saturationvapourpressuredeficit(meanTemperature,vapourPressure)
    extraterrestrialRadiation, solarDeclination = model_extraterrestrialradiation(latitude,dayOfYear)
    insolationFraction = model_insolationfraction(globalRadiation,extraterrestrialRadiation,angstromA,angstromB)
    netLongwaveRadiation, netRadiation = model_netradiation(globalRadiation,meanTemperature,vapourPressure,insolationFraction,albedo)
    potentialEvapotranspiration = model_penmanpotentialet(netRadiation,latentHeat,slopeVapourPressure,psychrometricConstant,saturationDeficit,windSpeed)

    return (psychrometricConstant, latentHeat, slopeVapourPressure, saturationDeficit, saturationVapourPressure, extraterrestrialRadiation, solarDeclination, insolationFraction, netLongwaveRadiation, netRadiation, potentialEvapotranspiration)