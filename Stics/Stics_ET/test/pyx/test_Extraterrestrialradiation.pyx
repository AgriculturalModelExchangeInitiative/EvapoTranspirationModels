#'Test generation'

from extraterrestrialradiation import *
from math import *
import numpy
 
 

def test_test1():
    params = extraterrestrialradiation(
    latitude = 29.652,
    dayOfYear = 1,
     )
    extraterrestrialRadiation_estimated = round(params[0], 3)
    extraterrestrialRadiation_computed = 20.2
    assert (extraterrestrialRadiation_estimated == extraterrestrialRadiation_computed)
    solarDeclination_estimated = round(params[1], 4)
    solarDeclination_computed = -0.4023
    assert (solarDeclination_estimated == solarDeclination_computed)