"""Generated Crop2ML-to-eCrops variable mappings."""

from ecrops.Printable import Printable
from ecrops.Step import Step


class LinkInputsToSlopeSaturationVapourPressure(Step):
    """Map inputs required by SlopeSaturationVapourPressure."""

    def getparameterslist(self):
        return {}

    def getinputslist(self):
        return {'meanTemperature': {'Description': 'mean air temperature of the day; STICS tmoy, protocol TAVD', 'Type': 'Number', 'UnitOfMeasure': 'degC', 'StatusVariable': 'status.stics_priestley_taylor_original.inputs.meanTemperature'}}

    def getoutputslist(self):
        return {'SlopeSaturationVapourPressure.meanTemperature': {'Description': 'mean air temperature of the day; STICS tmoy, protocol TAVD', 'Type': 'Number', 'UnitOfMeasure': 'degC', 'StatusVariable': 'status.slope_saturation_vapour_pressure.inputs.meanTemperature'}}

    def _ensure_namespaces(self, status):
        if not hasattr(status, 'slope_saturation_vapour_pressure'):
            status.slope_saturation_vapour_pressure = Printable()
        model = status.slope_saturation_vapour_pressure
        for section in ('parameters', 'inputs', 'states', 'rates', 'outputs'):
            if not hasattr(model, section):
                setattr(model, section, Printable())
        if not hasattr(status, 'stics_priestley_taylor_original'):
            status.stics_priestley_taylor_original = Printable()
        model = status.stics_priestley_taylor_original
        for section in ('parameters', 'inputs', 'states', 'rates', 'outputs'):
            if not hasattr(model, section):
                setattr(model, section, Printable())
        return status

    def setparameters(self, status):
        self._ensure_namespaces(status)
        return status

    def initialize(self, status):
        self._ensure_namespaces(status)
        status.slope_saturation_vapour_pressure.inputs.meanTemperature = status.stics_priestley_taylor_original.inputs.meanTemperature
        return status

    def integrate(self, status):
        return status

    def runstep(self, status):
        self._ensure_namespaces(status)
        status.slope_saturation_vapour_pressure.inputs.meanTemperature = status.stics_priestley_taylor_original.inputs.meanTemperature
        return status
