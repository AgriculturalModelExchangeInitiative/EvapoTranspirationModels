from datetime import datetime
from math import *
from stics_pt_pkg.psychrometricconstant import model_psychrometricconstant
from stics_pt_pkg.slopesaturationvapourpressure import model_slopesaturationvapourpressure
from stics_pt_pkg.netradiationequilibrium import model_netradiationequilibrium
from stics_pt_pkg.equilibriumevaporation import model_equilibriumevaporation
from stics_pt_pkg.priestleytaylorreferenceet import model_priestleytaylorreferenceet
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
    cdef float referenceEvapotranspiration
    psychrometricConstant = model_psychrometricconstant(atmosphericPressure)
    slopeVapourPressure = model_slopesaturationvapourpressure(meanTemperature)
    netRadiationEquivalentEvaporation = model_netradiationequilibrium(globalRadiation,albedo,latentHeat,transmissionCoefficient,netLongwaveConstant)
    equilibriumEvaporation = model_equilibriumevaporation(slopeVapourPressure,psychrometricConstant,netRadiationEquivalentEvaporation)
    referenceEvapotranspiration = model_priestleytaylorreferenceet(equilibriumEvaporation,alphaPT)

    return (psychrometricConstant, slopeVapourPressure, netRadiationEquivalentEvaporation, equilibriumEvaporation, referenceEvapotranspiration)