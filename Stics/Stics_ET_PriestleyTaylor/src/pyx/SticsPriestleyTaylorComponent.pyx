from datetime import datetime
from math import *
from Stics_ET_PriestleyTaylor.psychrometricconstant import model_psychrometricconstant
from Stics_ET_PriestleyTaylor.slopesaturationvapourpressure import model_slopesaturationvapourpressure
from Stics_ET_PriestleyTaylor.netradiationequilibrium import model_netradiationequilibrium
from Stics_ET_PriestleyTaylor.equilibriumevaporation import model_equilibriumevaporation
from Stics_ET_PriestleyTaylor.priestleytaylorpotentialet import model_priestleytaylorpotentialet
def model_sticspriestleytaylor(float atmosphericPressure,
      float meanTemperature,
      float globalRadiation,
      float albedo,
      float latentHeat,
      float transmissionCoefficient,
      float netLongwaveConstant,
      float alphaPT):
    cdef float psychrometricConstant
    cdef float slopeVapourPressure
    cdef float netRadiationEquivalentEvaporation
    cdef float equilibriumEvaporation
    cdef float potentialEvapotranspiration
    psychrometricConstant = model_psychrometricconstant(atmosphericPressure)
    slopeVapourPressure = model_slopesaturationvapourpressure(meanTemperature)
    netRadiationEquivalentEvaporation = model_netradiationequilibrium(globalRadiation,albedo,latentHeat,transmissionCoefficient,netLongwaveConstant)
    equilibriumEvaporation = model_equilibriumevaporation(slopeVapourPressure,psychrometricConstant,netRadiationEquivalentEvaporation)
    potentialEvapotranspiration = model_priestleytaylorpotentialet(equilibriumEvaporation,alphaPT)

    return (psychrometricConstant, slopeVapourPressure, netRadiationEquivalentEvaporation, equilibriumEvaporation, potentialEvapotranspiration)