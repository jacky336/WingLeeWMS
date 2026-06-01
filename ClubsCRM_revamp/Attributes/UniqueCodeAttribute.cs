using ClubsCRM.Model.Model.Table;
using ClubsCRM.Repository.Repository;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace WebApplication.Attributes
{
    public class UniqueCodeAttribute : ValidationAttribute
    {
        private readonly CRMWorkshopRepository _repository;
        protected override ValidationResult IsValid(object value, ValidationContext validationContext)
        {
            string code = (string)value;

            if (_repository.CheckWorkshopCampaignCodeExists(code))
            {
                return new ValidationResult("Unique campaign code is required.");
            }
          
            return ValidationResult.Success;
        }
    }
}