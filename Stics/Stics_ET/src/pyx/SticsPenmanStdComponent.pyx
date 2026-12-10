from datetime import datetime
from math import *
from Stics_ET.psychrometricconstantfromlatentheat import model_psychrometricconstantfromlatentheat
from Stics_ET.penmanpotentialet import model_penmanpotentialet
def model_sticspenmanstd(float latentHeat,
      float netRadiation,
      float slopeVapourPressure,
      float saturationDeficit,
      float windSpeed):
    cdef float psychrometricConstant
    cdef float potentialEvapotranspiration
    psychrometricConstant = model_psychrometricconstantfromlatentheat(latentHeat)
    potentialEvapotranspiration = model_penmanpotentialet(netRadiation,latentHeat,slopeVapourPressure,psychrometricConstant,saturationDeficit,windSpeed)

    return (psychrometricConstant, potentialEvapotranspiration)