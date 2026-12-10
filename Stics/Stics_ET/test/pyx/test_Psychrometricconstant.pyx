#'Test generation'

from psychrometricconstant import *
from math import *
import numpy
 
 

def test_test1():
    params = psychrometricconstant(
    atmosphericPressure = 1000.0,
     )
    psychrometricConstant_estimated = round(params, 5)
    psychrometricConstant_computed = 0.65
    assert (psychrometricConstant_estimated == psychrometricConstant_computed)