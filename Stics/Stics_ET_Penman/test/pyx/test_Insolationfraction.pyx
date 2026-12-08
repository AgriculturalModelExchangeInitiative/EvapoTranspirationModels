#'Test generation'

from insolationfraction import *
from math import *
import numpy
 
 

def test_test1():
    params = insolationfraction(
    angstromA = 0.18,
    angstromB = 0.62,
    globalRadiation = 10.0,
    extraterrestrialRadiation = 20.199,
     )
    insolationFraction_estimated = round(params, 4)
    insolationFraction_computed = 0.5082
    assert (insolationFraction_estimated == insolationFraction_computed)