"""Generated Crop2ML-to-eCrops variable mappings."""

from ecrops.Printable import Printable
from ecrops.Step import Step


class LinkInputsToSaturationVapourPressureDeficit(Step):
    """Map inputs required by SaturationVapourPressureDeficit."""

    def getparameterslist(self):
        return {}

    def getinputslist(self):
        return {'meanTemperature': {'Description': 'mean air temperature of the day; STICS tmoy, protocol TAVD', 'Type': 'Number', 'UnitOfMeasure': 'degC', 'StatusVariable': 'status.stics_penman_original.inputs.meanTemperature'}, 'vapourPressure': {'Description': 'vapour pressure in air; STICS tpm, protocol VPRSD (there in kPa, multiply by 10)', 'Type': 'Number', 'UnitOfMeasure': 'mbar', 'StatusVariable': 'status.stics_penman_original.inputs.vapourPressure'}}

    def getoutputslist(self):
        return {'SaturationVapourPressureDeficit.meanTemperature': {'Description': 'mean air temperature of the day; STICS tmoy, protocol TAVD', 'Type': 'Number', 'UnitOfMeasure': 'degC', 'StatusVariable': 'status.saturation_vapour_pressure_deficit.inputs.meanTemperature'}, 'SaturationVapourPressureDeficit.vapourPressure': {'Description': 'vapour pressure in air; STICS tpm, protocol VPRSD (there in kPa, multiply by 10)', 'Type': 'Number', 'UnitOfMeasure': 'mbar', 'StatusVariable': 'status.saturation_vapour_pressure_deficit.inputs.vapourPressure'}}

    def _ensure_namespaces(self, status):
        if not hasattr(status, 'saturation_vapour_pressure_deficit'):
            status.saturation_vapour_pressure_deficit = Printable()
        model = status.saturation_vapour_pressure_deficit
        for section in ('parameters', 'inputs', 'states', 'rates', 'outputs'):
            if not hasattr(model, section):
                setattr(model, section, Printable())
        if not hasattr(status, 'stics_penman_original'):
            status.stics_penman_original = Printable()
        model = status.stics_penman_original
        for section in ('parameters', 'inputs', 'states', 'rates', 'outputs'):
            if not hasattr(model, section):
                setattr(model, section, Printable())
        return status

    def setparameters(self, status):
        self._ensure_namespaces(status)
        return status

    def initialize(self, status):
        self._ensure_namespaces(status)
        status.saturation_vapour_pressure_deficit.inputs.meanTemperature = status.stics_penman_original.inputs.meanTemperature
        status.saturation_vapour_pressure_deficit.inputs.vapourPressure = status.stics_penman_original.inputs.vapourPressure
        return status

    def integrate(self, status):
        return status

    def runstep(self, status):
        self._ensure_namespaces(status)
        status.saturation_vapour_pressure_deficit.inputs.meanTemperature = status.stics_penman_original.inputs.meanTemperature
        status.saturation_vapour_pressure_deficit.inputs.vapourPressure = status.stics_penman_original.inputs.vapourPressure
        return status
