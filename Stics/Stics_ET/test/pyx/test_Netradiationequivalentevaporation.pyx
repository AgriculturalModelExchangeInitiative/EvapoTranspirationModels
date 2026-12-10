#'Test generation'

from netradiationequivalentevaporation import *
from math import *
import numpy
 
 

def test_test1():
    params = netradiationequivalentevaporation(
    latentHeat = 2.5,
    netRadiation = 4.8096,
     )
    netRadiationEquivalentEvaporation_estimated = round(params, 4)
    netRadiationEquivalentEvaporation_computed = 1.9238
    assert (netRadiationEquivalentEvaporation_estimated == netRadiationEquivalentEvaporation_computed)