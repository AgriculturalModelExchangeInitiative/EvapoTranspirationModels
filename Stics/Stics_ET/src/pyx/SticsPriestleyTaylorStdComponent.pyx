from datetime import datetime
from math import *
from Stics_ET.netradiationequivalentevaporation import model_netradiationequivalentevaporation
from Stics_ET.psychrometricconstantfromlatentheat import model_psychrometricconstantfromlatentheat
from Stics_ET.equilibriumevaporation import model_equilibriumevaporation
from Stics_ET.priestleytaylorpotentialet import model_priestleytaylorpotentialet
def model_sticspriestleytaylorstd(float netRadiation,
      float latentHeat,
      float slopeVapourPressure,
      float alphaPT):
    cdef float netRadiationEquivalentEvaporation
    cdef float psychrometricConstant
    cdef float equilibriumEvaporation
    cdef float potentialEvapotranspiration
    netRadiationEquivalentEvaporation = model_netradiationequivalentevaporation(netRadiation,latentHeat)
    psychrometricConstant = model_psychrometricconstantfromlatentheat(latentHeat)
    equilibriumEvaporation = model_equilibriumevaporation(slopeVapourPressure,psychrometricConstant,netRadiationEquivalentEvaporation)
    potentialEvapotranspiration = model_priestleytaylorpotentialet(equilibriumEvaporation,alphaPT)

    return (netRadiationEquivalentEvaporation, psychrometricConstant, equilibriumEvaporation, potentialEvapotranspiration)