
using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using NHBackendMigration.Constant;
using NHBackendMigration.Interface;
using NHBackendMigration.Models;
using NHBackendMigration.Services;
using NHBackendMigration.ViewModel;
using static NHBackendMigration.Models.VisaService;

namespace NHBackendMigration.Repositories
{
    public class VisaRepository : IVisaRepository
    {
        private readonly VisaDBContext _context;
        private readonly CommonDbContext _Coomoncontext;
        private readonly BlobStorageService _blobStorageService;
        private readonly string _folderName = "nhmigration";
        public readonly IHttpContextAccessor _contextAccessor;
        public VisaRepository(VisaDBContext context, CommonDbContext commonContext, BlobStorageService blobStorageService, IHttpContextAccessor contextAccessor)
        {
            _context = context;
            _Coomoncontext = commonContext;
            _blobStorageService = blobStorageService;
            _contextAccessor = contextAccessor;
        }

        public int GetCurrentUserId()
        {
            return Convert.ToInt32(_contextAccessor?.HttpContext?.Session.GetString("EmployeeId"));
        }

        public List<Listofvisa> GetVisaDetails()
        {
            var visaList = _context.VisaDetails.OrderByDescending(v => v.VisaId).ToList();
            var countryList = _Coomoncontext.TP_CountryMaster.ToList();

            var result = visaList.Select(visa => new Listofvisa
            {
                VisaId = visa.VisaId,
                VisaName = visa.VisaName,
                Slug = visa.Slug,
                StatusFlag = visa.StatusFlag,
                Country = countryList.FirstOrDefault(c => c.ID == visa.CountryId)?.Name ?? "Unknown",
                Processingtime = visa.Processingtime,
            }).ToList();

            return result;
        }
        public List<Listofvisa> ExportVisaDetails(string SearchText, int CountryId)
        {
            var visaList = _context.VisaDetails
                             .Where(v =>
                                (string.IsNullOrEmpty(SearchText) || v.VisaName.Contains(SearchText)) &&
                                (CountryId == 0 || v.CountryId == CountryId))
                              .OrderByDescending(v => v.VisaId).ToList();
            var countryList = _Coomoncontext.TP_CountryMaster.ToList();

            var result = visaList.Select(visa => new Listofvisa
            {
                VisaId = visa.VisaId,
                VisaName = visa.VisaName,
                Slug = visa.Slug,
                StatusFlag = visa.StatusFlag,
                Country = countryList.FirstOrDefault(c => c.ID == visa.CountryId)?.Name ?? "Unknown",
                Processingtime = visa.Processingtime,
            }).ToList();

            return result;
        }

        public List<CountryDto> GetCountryMasters(int? continentId)
        {
            var data = _Coomoncontext.TP_CountryMaster
                .Where(c => !continentId.HasValue || continentId == 0 || c.ContinentId == continentId)
                .Select(c => new CountryDto
                {
                    Id = c.ID,
                    Name = c.Name
                })
                .ToList();

            return data;
        }
        public List<CotinentDto> GetContinentMasters()
        {
            var data = _Coomoncontext.TP_ContinentsMaster
       .Select(c => new CotinentDto { Id = c.Id, Name = c.Name })
       .ToList();
            return data;
        }
        public CotinentDto GetContinentByCountryId(int countryId)
        {
            var result = (from country in _Coomoncontext.TP_CountryMaster
                          join continent in _Coomoncontext.TP_ContinentsMaster
                          on country.ContinentId equals continent.Id
                          where country.ID == countryId
                          select new CotinentDto
                          {
                              Id = continent.Id,
                              Name = continent.Name
                          }).FirstOrDefault();

            return result;
        }


        public CountryResponseDto GetNationalitiesAndResidencies()
        {
            var allCountries = _Coomoncontext.TP_CountryMaster
                .Select(c => new CountryDto
                {
                    Id = c.ID,
                    Name = c.Name,
                    Nationality = c.Nationality
                })
                .ToList();

            return new CountryResponseDto
            {
                Nationalities = allCountries.Select(x => new CountryDto
                {
                    Id = x.Id,
                    Name = x.Nationality
                }).ToList(),

                Residencies = allCountries.Select(x => new CountryDto
                {
                    Id = x.Id,
                    Name = x.Name
                }).ToList()
            };
        }

        public VisaDetailsEnt CreateVisaList(VisaDetailsEnt visaDetails)
        {
            if (visaDetails == null)
            {
                throw new ArgumentNullException(nameof(visaDetails));
            }
            _context.VisaDetails.Add(visaDetails);
            _context.SaveChanges();
            return visaDetails;
        }

        public VisaSaveResult SaveVisaDetails(SVisaDetailsEnt model)
        {
            string Result = string.Empty;
            VisaSaveResult visaSaveResult = new VisaSaveResult();
            int _newvisaid = 0;

            if (model == null)
            {
                visaSaveResult.Message = "Invalid data received";
                visaSaveResult.IsSuccess = false;
                visaSaveResult.VisaId = _newvisaid;
                return visaSaveResult;
            }
            else
            {
                try
                {
                    string _slug = string.Empty;
                    //bool isslugexist = false;
                    var excsiitngslug = _context.VisaDetails.Where(x => x.VisaName == model.VisaName).ToList();

                    _slug = !string.IsNullOrEmpty(model.Slug) ? model.Slug.Replace(" ", "-") : model.VisaName.Replace(" ", "-");

                    VisaDetailsEnt visaDetailsEnt = new VisaDetailsEnt();

                    visaDetailsEnt.VisaName = model.VisaName;
                    visaDetailsEnt.CountryId = model.CountryId;

                    visaDetailsEnt.StatusFlag = model.StatusFlag;
                    visaDetailsEnt.ShortDescription = model.ShortDescription;
                    visaDetailsEnt.IsEVIsa = model.IsEVIsa;
                    visaDetailsEnt.IsOnArrival = model.IsOnArrival;

                    visaDetailsEnt.offers = model.offers;
                    visaDetailsEnt.TagOnThumbnail = model.TagOnThumbnail;
                    visaDetailsEnt.CouponTag = model.CouponTag;
                    visaDetailsEnt.DiscountTag = model.DiscountTag;
                    visaDetailsEnt.GrandTotalTag = model.GrandTotalTag;
                    visaDetailsEnt.SeatsLeftTag = model.SeatsLeftTag;
                    visaDetailsEnt.Tag2OfCard = model.Tag2OfCard;
                    visaDetailsEnt.CutPrice = model.CutPrice;
                    visaDetailsEnt.Slug = _slug;
                    visaDetailsEnt.Processingtime = model.Processingtime;
                    visaDetailsEnt.Continentid = model.Continentid;
                    visaDetailsEnt.CreatedOn = DateTime.Now;
                    visaDetailsEnt.CreatedBy = GetCurrentUserId();
                    _context.VisaDetails.Add(visaDetailsEnt);
                    _context.SaveChanges();
                    _newvisaid = visaDetailsEnt.VisaId;
                    foreach (var resedency in model.Residency)
                    {
                        Residency residency = new Residency();
                        if (resedency != null)
                        {
                            residency.VisaId = visaDetailsEnt.VisaId;
                            residency.CountryId = Convert.ToInt32(resedency.CountryId);
                            residency.StatusFlag = true;
                            _context.Visa_Residency.Add(residency);
                            _context.SaveChanges();
                        }
                    }
                    foreach (var nationalities in model.Nationalities)
                    {
                        Nationality nationality = new Nationality();
                        if (nationalities != null)
                        {
                            nationality.VisaId = visaDetailsEnt.VisaId;
                            nationality.CountryId = Convert.ToInt32(nationalities.CountryId);
                            nationality.StatusFlag = true;
                            _context.Visa_Nationality.Add(nationality);
                            _context.SaveChanges();
                        }
                    }


                    Result = $"Visa details saved successfully!";
                    visaSaveResult.Message = Result;
                    visaSaveResult.IsSuccess = true;
                    visaSaveResult.VisaId = _newvisaid;
                    return visaSaveResult;
                }
                catch (Exception ex)
                {
                    Result = "Internal server error: " + ex.Message;
                    visaSaveResult.Message = Result;
                    visaSaveResult.IsSuccess = false;
                    visaSaveResult.VisaId = _newvisaid;


                }
                return visaSaveResult;
            }
        }

        public VisaSaveResult EditVisaDetails(SVisaDetailsEnt model)
        {
            VisaSaveResult visaSaveResult = new VisaSaveResult();
            try
            {
                string _slug = !string.IsNullOrEmpty(model.Slug) ? model.Slug.Replace(" ", "-") : model.VisaName.Replace(" ", "-");

                var visadetail = _context.VisaDetails.FirstOrDefault(x => x.VisaId == model.VisaId);
                if (visadetail != null)
                {
                    visadetail.CountryId = model.CountryId;
                    visadetail.Continentid = model.Continentid;
                    visadetail.VisaName = model.VisaName;
                    visadetail.CutPrice = model.CutPrice;
                    visadetail.offers = model.offers;
                    visadetail.ShortDescription = model.ShortDescription;
                    visadetail.IsOnArrival = model.IsOnArrival;
                    visadetail.IsEVIsa = model.IsEVIsa;
                    visadetail.StatusFlag = model.StatusFlag;
                    visadetail.Slug = _slug;
                    visadetail.Processingtime = model.Processingtime;
                    visadetail.UpdatedBy = GetCurrentUserId();
                    visadetail.UpdatedOn = DateTime.Now;
                    visadetail.TagOnThumbnail = model.TagOnThumbnail;
                    visadetail.CouponTag = model.CouponTag;
                    visadetail.DiscountTag = model.DiscountTag;
                    visadetail.GrandTotalTag = model.GrandTotalTag;
                    visadetail.SeatsLeftTag = model.SeatsLeftTag;
                    visadetail.Tag2OfCard = model.Tag2OfCard;
                }

                var existingResidency = _context.Visa_Residency.Where(x => x.VisaId == model.VisaId).ToList();
                var existingNationality = _context.Visa_Nationality.Where(x => x.VisaId == model.VisaId).ToList();


                if (model.Residency == null || model.Residency.Count == 0)
                {
                    foreach (var res in existingResidency)
                    {
                        res.StatusFlag = false;
                    }
                }
                else
                {
                    foreach (var res in existingResidency)
                    {
                        bool existsInModel = model.Residency.Any(x => x.CountryId == res.CountryId.ToString());
                        res.StatusFlag = existsInModel;
                    }

                    foreach (var resedency in model.Residency)
                    {
                        int countryId = Convert.ToInt32(resedency.CountryId);
                        if (!existingResidency.Any(x => x.CountryId == countryId))
                        {
                            Residency newRes = new Residency
                            {
                                VisaId = model.VisaId,
                                CountryId = countryId,
                                StatusFlag = true
                            };
                            _context.Visa_Residency.Add(newRes);
                        }
                    }
                }
                foreach (var nat in existingNationality)
                {
                    bool existsInModel = model.Nationalities.Any(x => x.CountryId == nat.CountryId.ToString());
                    nat.StatusFlag = existsInModel;
                }

                foreach (var nationality in model.Nationalities)
                {
                    int countryId = Convert.ToInt32(nationality.CountryId);
                    if (!existingNationality.Any(x => x.CountryId == countryId))
                    {
                        Nationality newNat = new Nationality
                        {
                            VisaId = model.VisaId,
                            CountryId = countryId,
                            StatusFlag = true
                        };
                        _context.Visa_Nationality.Add(newNat);
                    }
                }

                _context.SaveChanges();

                visaSaveResult.IsSuccess = true;
                visaSaveResult.Message = "Visa details saved successfully!";
                visaSaveResult.VisaId = model.VisaId;
            }
            catch (Exception ex)
            {
                visaSaveResult.IsSuccess = false;
                visaSaveResult.Message = "Internal server error: " + ex.Message;
                visaSaveResult.VisaId = model.VisaId;
            }

            return visaSaveResult;
        }


        public VisaViewModel EditVisa(string visaid)
        {
            var visaId = visaid;
            VisaViewModel visaViewModel = new VisaViewModel();
            if (!string.IsNullOrEmpty(visaId))
            {
                int _visaid = Convert.ToInt32(visaId);

                var visa = _context.VisaDetails.FirstOrDefault(v => v.VisaId == _visaid);
                var nationality = _context.Visa_Nationality.Where(x => x.VisaId == _visaid && x.StatusFlag == true).ToList();
                var Resedncy = _context.Visa_Residency.Where(x => x.VisaId == _visaid && x.StatusFlag == true).ToList();


                if (visa != null)
                {

                    var model = new VisaViewModel
                    {
                        VisaId = visa.VisaId,
                        VisaName = visa.VisaName,
                        CountryId = visa.CountryId,
                        Continentid = visa.Continentid,
                        IsEVIsa = visa.IsEVIsa,
                        IsOnArrival = visa.IsOnArrival,
                        Slug = visa.Slug,
                        StatusFlag = visa.StatusFlag,
                        ShortDescription = visa.ShortDescription,
                        CutPrice = visa.CutPrice,
                        offers = visa.offers,
                        Processingtime = visa.Processingtime,
                        Nationalities = nationality.Select(n => n.CountryId).ToList(),
                        Residencies = Resedncy.Select(r => r.CountryId).ToList(),
                        Tag2OfCard = visa.Tag2OfCard,
                        TagOnThumbnail = visa.TagOnThumbnail,
                        CouponTag=visa.CouponTag,
                        SeatsLeftTag=visa.SeatsLeftTag,
                        GrandTotalTag=visa.GrandTotalTag,
                        DiscountTag=visa.DiscountTag,
                    };
                    visaViewModel = model;


                }

            }
            return (visaViewModel);
        }
        public string SaveVisaDescription(Descriptiomodel model) //n
        {
            string Result = string.Empty;
            var generatedId = 0;
            try
            {
                var existingVisa = _context.Visa_Descriptions.FirstOrDefault(v => v.VisaId == model.VisaId);

                if (existingVisa == null)
                {

                    var newDescription = new DescriptionEnt
                    {
                        FullDescription = !string.IsNullOrEmpty(model.FullDescription) ? model.FullDescription : string.Empty,

                        Eligiblitytext = !string.IsNullOrEmpty(model.Eligiblitytext) ? model.Eligiblitytext : string.Empty,

                        TermsConditions = !string.IsNullOrEmpty(model.TermsConditions) ? model.TermsConditions : string.Empty,
                        Visadocs = !string.IsNullOrEmpty(model.Visadocs) ? model.Visadocs : string.Empty,
                        specialnotes = !string.IsNullOrEmpty(model.specialnotes) ? model.specialnotes : string.Empty,
                        Holidayassit = !string.IsNullOrEmpty(model.Holidayassit) ? model.Holidayassit : string.Empty,
                        VisaId = model.VisaId,
                        CreatedBy = GetCurrentUserId(),
                        CreatedOn = DateTime.Now
                    };
                    _context.Visa_Descriptions.Add(newDescription);
                    _context.SaveChanges();
                    generatedId = newDescription.DescriptionID;
                }
                else
                {
                    existingVisa.FullDescription = !string.IsNullOrEmpty(model.FullDescription) ? model.FullDescription : string.Empty;
                    existingVisa.Eligiblitytext = !string.IsNullOrEmpty(model.Eligiblitytext) ? model.Eligiblitytext : string.Empty;
                    existingVisa.TermsConditions = !string.IsNullOrEmpty(model.TermsConditions) ? model.TermsConditions : string.Empty;
                    existingVisa.Visadocs = !string.IsNullOrEmpty(model.Visadocs) ? model.Visadocs : string.Empty;
                    existingVisa.specialnotes = !string.IsNullOrEmpty(model.specialnotes) ? model.specialnotes : string.Empty;
                    existingVisa.Holidayassit = !string.IsNullOrEmpty(model.Holidayassit) ? model.Holidayassit : string.Empty;
                    generatedId = existingVisa.DescriptionID;
                    existingVisa.UpdatedOn = DateTime.Now;
                    existingVisa.UpdatedBy = GetCurrentUserId();
                    _context.SaveChanges();
                }
                if (model.data != null && model.data.Any())
                {
                    foreach (var item in model.data)
                    {
                        var existingExtraDesc = _context.Visa_ExtraDescriptions
                            .FirstOrDefault(v => v.id == item.DescriptionId);

                        if (existingExtraDesc == null)
                        {

                            var extraDescriptionEnt = new ExtraDescriptionEnt
                            {
                                DescriptionEntVisaId = model.VisaId,
                                DescriptionName = item.DescriptionName,
                                Description = item.Description,
                                StatusFlag = item.StatusFlag,
                                DescriptionId = generatedId,
                                CreatedBy = GetCurrentUserId(),
                                CreatedOn = DateTime.Now
                            };
                            _context.Visa_ExtraDescriptions.Add(extraDescriptionEnt);
                        }
                        else
                        {

                            existingExtraDesc.DescriptionName = item.DescriptionName;
                            existingExtraDesc.Description = item.Description;
                            existingExtraDesc.StatusFlag = item.StatusFlag;
                            existingExtraDesc.UpdatedBy = GetCurrentUserId();
                            existingExtraDesc.UpdatedOn = DateTime.Now;
                        }
                    }
                }


                _context.SaveChanges();

                return Result = "Visa description updated successfully!";
            }
            catch (Exception ex)
            {
                return Result = "Error: " + ex.Message;
            }
        }

        public List<FAQ> GetVisaFAQs(int visaId)
        {
            List<FAQ> fAQs = new List<FAQ>();
            fAQs = _context.Visa_FAQ.Where(f => f.Visaid == visaId && f.StatusFlag == true).ToList();

            return fAQs;
        }
        public VisaDescriptionResult GetVisaDescriptionAsync(int visaId)
        {
            if (visaId <= 0)
            {
                throw new ArgumentException("Invalid Visa ID", nameof(visaId));
            }


            var visaDetails = _context.Visa_Descriptions
                .Where(d => d.VisaId == visaId)
                .Select(d => new DescriptionEnt
                {
                    FullDescription = d.FullDescription,
                    Eligiblitytext = d.Eligiblitytext,
                    Holidayassit = d.Holidayassit,
                    specialnotes = d.specialnotes,
                    TermsConditions = d.TermsConditions,
                    Visadocs = d.Visadocs
                })
                .FirstOrDefault();


            if (visaDetails == null)
            {
                visaDetails = new DescriptionEnt
                {
                    FullDescription = string.Empty,
                    Eligiblitytext = string.Empty,
                    Holidayassit = string.Empty,
                    specialnotes = string.Empty,
                    TermsConditions = string.Empty,
                    Visadocs = string.Empty
                };
            }


            var extraDescriptions = _context.Visa_ExtraDescriptions
                .Where(ed => ed.DescriptionEntVisaId == visaId && ed.StatusFlag)
                .ToList();


            return new VisaDescriptionResult
            {
                VisaDetails = visaDetails,
                ExtraDescriptions = extraDescriptions ?? new List<ExtraDescriptionEnt>()
            };
        }

        public IEnumerable<VisaOption> GetVisaOptions(int visaId)
        {
            if (visaId <= 0)
            {
                throw new ArgumentException("Invalid Visa ID", nameof(visaId));
            }

            return _context.VisaOptions
           .Where(d => d.VisaId == visaId && d.StatusFlag)
           .OrderByDescending(d => d.VisaOptionId)
           .Select(d => new VisaOption
           {


               VisaId = d.VisaId,
               VisaOptionId = d.VisaOptionId,
               Validity = d.Validity,
               VisaOptionDescription = d.VisaOptionDescription,
               VisaOptionName = d.VisaOptionName,
               Entrymode = d.Entrymode,
               StatusFlag = d.StatusFlag,
               StayPeriod = d.StayPeriod


           }).ToList();

        }

        public IEnumerable<Visaimage> GetimageOptions(int visaId)
        {
            if (visaId <= 0)
            {
                throw new ArgumentException("Invalid Visa ID", nameof(visaId));
            }

            return _context.Visa_image
           .Where(d => d.VisaId == visaId && d.IsActive == true)
           .OrderByDescending(d => d.VisaimageId).ToList();


        }

        public async Task<string> UploadFilesAsync(IFormCollection form)
        {
            var files = form.Files;
            string visaId = form["visaid"];
            string alternateText = form["alternateText"];
            const long maxFileSize = 200 * 1024;

            if (files.Count == 0)
            {
                throw new ArgumentException("No files selected.");
            }
            if (string.IsNullOrEmpty(visaId))
            {
                throw new ArgumentException("Visa ID is required.");
            }

            foreach (var file in files)
            {
                if (!file.ContentType.StartsWith("image/"))
                {
                    throw new ArgumentException("Invalid file type. Only images are allowed.");
                }
                if (file.Length > maxFileSize)
                {
                    throw new ArgumentException("File size exceeds 200 KB limit.");
                }

                string fileName = Path.Combine(_folderName, "Visa", "Visaimages", visaId,
                    Path.GetRandomFileName() + Path.GetExtension(file.FileName))
                    .Replace("\\", "/");

                using var stream = file.OpenReadStream();
                var fileUrl = await _blobStorageService.UploadFileAsync(stream, fileName, file.ContentType);

                if (!string.IsNullOrEmpty(fileUrl))
                {
                    Visaimage image = new Visaimage
                    {
                        VisaId = Convert.ToInt32(visaId),
                        AlternateText = alternateText,
                        imagepath = fileName,
                        IsActive = true,
                        IsFrontImage = 0,
                        CreatedBy = GetCurrentUserId(),
                        CreatedOn = DateTime.Now
                    };

                    _context.Visa_image.Add(image);
                    _context.SaveChanges();
                }
            }

            return "Files uploaded successfully.";
        }

        public (bool Success, string Message) PerformImageAction(int imageId, string action, int visaId)
        {
            var existingImage = _context.Visa_image.FirstOrDefault(v => v.VisaimageId == imageId);
            var allImagesOnVisaId = _context.Visa_image
                .Where(x => x.VisaId == visaId && x.IsActive)
                .OrderBy(x => x.VisaimageId)
                .ToList();

            if (existingImage == null)
            {
                return (false, "Image not found.");
            }

            bool wasBanner = existingImage.IsFrontImage == 2;
            bool wasThumbnail = existingImage.IsFrontImage == 1;

            if (action == "DELETE")
            {
                existingImage.IsActive = false;
                existingImage.IsFrontImage = 0;
                existingImage.UpdatedOn = DateTime.Now;
                existingImage.UpdatedBy = GetCurrentUserId();
                _context.SaveChanges();

                if (wasBanner || wasThumbnail)
                {
                    int nextType = wasBanner ? 2 : 1;
                    var nextImage = allImagesOnVisaId.FirstOrDefault(x => x.VisaimageId > imageId && x.IsFrontImage == 0)
                                    ?? allImagesOnVisaId.FirstOrDefault(x => x.IsFrontImage == 0);

                    if (nextImage != null)
                    {
                        nextImage.IsFrontImage = nextType;
                        _context.SaveChanges();
                    }
                }
                return (true, "Image deleted successfully.");
            }
            else if (action == "FRONTIMAGE2" || action == "FRONTIMAGE1")
            {
                int newFrontImageType = (action == "FRONTIMAGE2") ? 2 : 1;
                var currentFrontImage = allImagesOnVisaId.FirstOrDefault(x => x.IsFrontImage == newFrontImageType);
                if (currentFrontImage != null)
                {
                    currentFrontImage.IsFrontImage = 0;
                }


                if ((newFrontImageType == 2 && existingImage.IsFrontImage == 1) ||
                    (newFrontImageType == 1 && existingImage.IsFrontImage == 2))
                {
                    int previousType = (newFrontImageType == 2) ? 1 : 2;
                    var nextImage = allImagesOnVisaId.FirstOrDefault(x => x.VisaimageId > imageId && x.IsFrontImage == 0)
                                    ?? allImagesOnVisaId.FirstOrDefault(x => x.IsFrontImage == 0);

                    if (nextImage != null)
                    {
                        nextImage.IsFrontImage = previousType;
                    }
                }

                existingImage.IsFrontImage = newFrontImageType;
                existingImage.UpdatedBy = GetCurrentUserId();
                existingImage.UpdatedOn = DateTime.Now;
                _context.SaveChanges();

                return (true, (newFrontImageType == 2) ? "Banner set successfully." : "Thumbnail set successfully.");
            }
            else
            {
                return (false, "Invalid action.");
            }
        }
        public (bool Success, string Message) SaveVisaOptions(int visaId, List<VisaOptionEnt> visaOptions)
        {
            try
            {
                decimal price = 0.00M;

                if (visaOptions == null || visaOptions.Count == 0)
                {
                    return (false, "No data received.");
                }


                var visaOptionId = visaOptions
                    .Where(v => v.VisaId == visaId)
                    .Select(v => v.VisaOptionId)
                    .FirstOrDefault();

                var existingOptions = _context.VisaOptions
                    .Where(v => v.VisaOptionId == visaOptionId)
                    .ToList();

                List<VisaOptionEnt> newOptions = new List<VisaOptionEnt>();

                if (existingOptions == null || existingOptions.Count == 0)
                {
                    foreach (var option in visaOptions)
                    {
                        var newOption = new VisaOptionEnt
                        {
                            VisaId = visaId,
                            VisaOptionName = option.VisaOptionName,
                            VisaOptionDescription = option.VisaOptionDescription,
                            StatusFlag = true,
                            Validity = option.Validity,
                            Entrymode = option.Entrymode,
                            StayPeriod = option.StayPeriod,
                            CreatedBy = GetCurrentUserId(),
                            CreatedOn = DateTime.Now
                        };

                        _context.VisaOptions.Add(newOption);
                        newOptions.Add(newOption);
                    }
                }
                else
                {
                    foreach (var option in visaOptions)
                    {
                        var existingOption = existingOptions.FirstOrDefault(v => v.VisaOptionId == option.VisaOptionId);

                        if (existingOption != null)
                        {
                            bool isVisaOptionNameChanged = existingOption.VisaOptionName != option.VisaOptionName;

                            existingOption.VisaOptionName = option.VisaOptionName;
                            existingOption.VisaOptionDescription = option.VisaOptionDescription;
                            existingOption.Validity = option.Validity;
                            existingOption.Entrymode = option.Entrymode;
                            existingOption.StayPeriod = option.StayPeriod;
                            existingOption.UpdatedBy = GetCurrentUserId();
                            existingOption.UpdatedOn = DateTime.Now;
                            if (isVisaOptionNameChanged)
                            {
                                var visaBuyings = _context.VisaBuyings
                                    .Where(vb => vb.VisaOptionId == existingOption.VisaOptionId)
                                    .ToList();

                                foreach (var visaBuying in visaBuyings)
                                {
                                    visaBuying.VisaOptionName = option.VisaOptionName;
                                }
                            }
                        }
                        else
                        {
                            var newOption = new VisaOptionEnt
                            {
                                VisaId = visaId,
                                VisaOptionName = option.VisaOptionName,
                                VisaOptionDescription = option.VisaOptionDescription,
                                StatusFlag = true,
                                Validity = option.Validity,
                                Entrymode = option.Entrymode,
                                StayPeriod = option.StayPeriod,
                                CreatedBy = GetCurrentUserId(),
                                CreatedOn = DateTime.Now
                            };

                            _context.VisaOptions.Add(newOption);
                            newOptions.Add(newOption);
                        }
                    }
                }

                _context.SaveChanges();


                foreach (var option in newOptions)
                {
                    _context.VisaBuyings.AddRange(new List<VisaBuyingEnt>
                {
                    new VisaBuyingEnt
                    {
                        VisaOptionId = option.VisaOptionId,
                        Type = "EXPRESS",
                        BuyingPrice = price,
                        StatusFlag = true,
                        VisaOptionName = option.VisaOptionName
                    },
                    new VisaBuyingEnt
                    {
                        VisaOptionId = option.VisaOptionId,
                        Type = "NORMAL",
                        BuyingPrice = price,
                        StatusFlag = true,
                        VisaOptionName = option.VisaOptionName
                    }
                });
                }

                _context.SaveChanges();

                return (true, "Visa options saved successfully.");
            }
            catch (Exception ex)
            {
                return (false, "Error: " + ex.Message);
            }
        }
        public IEnumerable<VisaBuyingEnt> GetVisaBuying(int visaId)
        {

            var visaOptionIds = _context.VisaOptions
                .Where(x => x.VisaId == visaId && x.StatusFlag)
                .Select(x => x.VisaOptionId)
                .ToList();


            var visaBuyingData = _context.VisaBuyings
                .Where(v => visaOptionIds.Contains(v.VisaOptionId))
                .ToList();

            return visaBuyingData;
        }

        public (bool Success, string Message) SaveVisaBuying(int visaId, List<VisaBuyingEnt> data)
        {
            try
            {
                if (data == null || data.Count == 0)
                {
                    return (false, "No valid price data received.");
                }


                var visaOptionIds = _context.VisaOptions
                    .Where(v => v.VisaId == visaId)
                    .Select(v => v.VisaOptionId)
                    .ToList();


                var visaBuyingList = _context.VisaBuyings
                    .Where(x => visaOptionIds.Contains(x.VisaOptionId))
                    .ToList();


                foreach (var visaBuying in visaBuyingList)
                {
                    if (visaBuying.Type == "EXPRESS")
                    {
                        var exp = data.FirstOrDefault(v => v.VisaOptionId == visaBuying.VisaOptionId && v.Type == "EXPRESS");
                        if (exp != null)
                        {
                            visaBuying.BuyingPrice = exp.BuyingPrice;
                        }
                    }
                    else if (visaBuying.Type == "NORMAL")
                    {
                        var nrm = data.FirstOrDefault(v => v.VisaOptionId == visaBuying.VisaOptionId && v.Type == "NORMAL");
                        if (nrm != null)
                        {
                            visaBuying.BuyingPrice = nrm.BuyingPrice;
                        }
                    }
                }

                _context.SaveChanges();

                return (true, "Visa buying prices saved successfully.");
            }
            catch (Exception ex)
            {
                return (false, "Error: " + ex.Message);
            }
        }

        public (bool Success, string Message) SaveFAQs(List<FAQ> faqs)
        {
            try
            {
                if (faqs != null && faqs.Count > 0)
                {
                    foreach (var faq in faqs)
                    {
                        _context.Visa_FAQ.Add(new FAQ
                        {
                            Visaid = faq.Visaid,
                            Question = faq.Question,
                            Answer = faq.Answer,
                            StatusFlag = true,
                            CreatedBy = GetCurrentUserId(),
                            CreatedOn = DateTime.Now
                        });
                    }
                    _context.SaveChanges();
                }
                return (true, "FAQs saved successfully!");
            }
            catch (Exception ex)
            {
                return (false, ex.Message);
            }
        }

        public (bool Success, string Message) DeleteVisaOption(int visaOptionId)
        {
            try
            {
                var visaOption = _context.VisaOptions.FirstOrDefault(v => v.VisaOptionId == visaOptionId);
                if (visaOption == null)
                {
                    return (false, "Visa option not found.");
                }


                visaOption.StatusFlag = false;
                visaOption.UpdatedBy = GetCurrentUserId();
                visaOption.UpdatedOn = DateTime.Now;


                var visaBuyings = _context.VisaBuyings.Where(vb => vb.VisaOptionId == visaOptionId).ToList();
                foreach (var item in visaBuyings)
                {
                    item.StatusFlag = false;
                }

                _context.SaveChanges();

                return (true, "Visa option deleted successfully.");
            }
            catch (Exception ex)
            {
                return (false, "Error: " + ex.Message);
            }
        }
        public (bool Success, string Message) UpdateFAQ(FAQ updatedFaq)
        {
            if (updatedFaq == null || updatedFaq.id <= 0)
            {
                return (false, "Invalid FAQ data.");
            }

            var faq = _context.Visa_FAQ.FirstOrDefault(f => f.id == updatedFaq.id);
            if (faq == null)
            {
                return (false, "FAQ not found.");
            }

            faq.Question = updatedFaq.Question;
            faq.Answer = updatedFaq.Answer;
            faq.UpdatedOn = DateTime.Now;
            faq.UpdatedBy = GetCurrentUserId();

            try
            {
                _context.SaveChanges();
                return (true, "FAQ updated successfully.");
            }
            catch (Exception ex)
            {

                return (false, "An error occurred while updating the FAQ.");
            }
        }

        public (bool Success, string Message) DeleteFAQ(int id)
        {
            if (id <= 0)
            {
                return (false, "Invalid FAQ Id.");
            }

            var faq = _context.Visa_FAQ.FirstOrDefault(f => f.id == id);
            if (faq == null)
            {
                return (false, "FAQ not found.");
            }

            try
            {
                faq.StatusFlag = false;
                faq.UpdatedBy = GetCurrentUserId();
                faq.UpdatedOn = DateTime.Now;
                _context.SaveChanges();
                return (true, "FAQ deleted successfully.");
            }
            catch (Exception ex)
            {

                return (false, "An error occurred while deleting the FAQ." + ex.Message);
            }
        }

        public (bool Success, string Message) UpdateAlternateText(UpdateAlternateTextModel model)
        {
            var image = _context.Visa_image.FirstOrDefault(x => x.VisaimageId == model.VisaImageId);
            if (image == null)
            {
                return (false, "Image not found.");
            }

            image.AlternateText = model.AlternateText;
            image.UpdatedBy = GetCurrentUserId();
            image.UpdatedOn = DateTime.Now;
            _context.SaveChanges();
            return (true, "Alternate text updated successfully.");
        }
        public (bool Success, string Message) DeleteDescription(int id)
        {
            try
            {
                var description = _context.Visa_ExtraDescriptions.FirstOrDefault(v => v.id == id);
                if (description != null)
                {
                    description.StatusFlag = false;
                    _context.SaveChanges();
                    return (true, "Deleted successfully!");
                }
                return (false, "Description not found!");
            }
            catch (Exception ex)
            {
                return (false, "Error: " + ex.Message);
            }
        }

        #region Visa Facilities
        public ResponseModel AddOrUpdateVisaFacilities(VisaFacility VisaFacilities)
        {
            #region
            var response = new ResponseModel();
            string UpdatedFileName = "";
            try
            {
                // Check if PackageTypeName or Slug already exists
                bool isDuplicate = _context.VisaFacilities
                    .Any(p => (p.FacilityName == VisaFacilities.FacilityName && p.FacilityId != VisaFacilities.FacilityId));

                if (isDuplicate)
                {
                    response.Status = StatusEnums.error.ToString();
                    response.Message = "Facility Name already exists.";
                    return response;
                }
                VisaFacilities.FacilityName = VisaFacilities.FacilityName?.Trim();
                // Check if the entity already exists based on its ID
                if (VisaFacilities.FacilityId == 0)
                {
                    var newVisaFacilities = new VisaFacility
                    {
                        FacilityName = VisaFacilities.FacilityName,
                        FacilityDesc = VisaFacilities.FacilityDesc,
                        Status = true,
                        Icon = "",
                        CreatedBy = GetCurrentUserId(),
                        CreatedOn = DateTime.Now
                    };

                    _context.VisaFacilities.Add(newVisaFacilities);
                    _context.SaveChanges();
                    newVisaFacilities.Icon = VisaFacilities.Icon.Replace("@ID", newVisaFacilities.FacilityId.ToString());
                    _context.SaveChanges();
                    UpdatedFileName = newVisaFacilities.Icon;
                    // If the ID is 0, consider this a new entity and add it.
                    //_Dbcontext.StaycationFacilities.Add(staycationFacilities);
                    response.Message = "Visa Facilities added successfully.";
                }
                else
                {
                    // Otherwise, try to find the existing record.
                    var existingType = _context.VisaFacilities.FirstOrDefault(st => st.FacilityId == VisaFacilities.FacilityId);
                    if (existingType == null)
                    {
                        // If not found, treat it as a new entity.
                        _context.VisaFacilities.Add(VisaFacilities);
                        response.Message = "Visa Facilities added successfully.";
                    }
                    else
                    {
                        // Update properties on the existing entity.
                        existingType.FacilityCode = VisaFacilities.FacilityCode;
                        existingType.FacilityName = VisaFacilities.FacilityName;
                        existingType.FacilityDesc = VisaFacilities.FacilityDesc;
                        existingType.UpdatedBy = GetCurrentUserId();
                        existingType.UpdatedOn = DateTime.Now;
                        //existingType.Icon = staycationFacilities.Icon;
                        //existingType.Status = staycationFacilities.Status;
                        if (VisaFacilities.Icon != "")
                        {
                            existingType.Icon = VisaFacilities.Icon;
                        }
                        // If there are additional properties to update, do so here.
                        response.Message = "Visa Facilities updated successfully.";
                    }
                    UpdatedFileName = VisaFacilities.Icon;
                    // Persist changes in the database.
                    _context.SaveChanges();
                }


                response.Status = "Success";
                response.Data = UpdatedFileName;
            }
            catch (Exception ex)
            {
                response.Status = "Error";
                response.Data = null;
                response.Message = "An error occurred while adding/updating the Visa Facilities: " + ex.Message;
            }

            return response;
            #endregion
        }


        public ResponseModel GetVisaFacilities()
        {
            var response = new ResponseModel();
            try
            {
                // Retrieve all Visa types from the VisaDBContext
                var VisaFacilities = _context.VisaFacilities.Select(st => new VisaFacilityList
                {
                    FacilityId = st.FacilityId,  // Include other necessary columns
                    FacilityCode = st.FacilityCode,
                    FacilityName = st.FacilityName,
                    Icon = st.Icon,
                    FacilityDesc = st.FacilityDesc,
                    Status = st.Status ? "Active" : "In-Active"
                }).ToList();

                response.Status = "Success";
                response.Data = VisaFacilities;
                response.Message = "Visa Facilities retrieved successfully.";
            }
            catch (Exception ex)
            {
                response.Status = "Error";
                response.Data = null;
                response.Message = "An error occurred while retrieving the Visa facilities: " + ex.Message;
            }

            return response;
        }

        public ResponseModel DeleteVisaFacilities(int id)
        {
            var response = new ResponseModel();
            try
            {
                // Find the Visa type by its ID
                var VisaFacilities = _context.VisaFacilities.FirstOrDefault(st => st.FacilityId == id);
                if (VisaFacilities == null)
                {
                    response.Status = "Error";
                    response.Data = null;
                    response.Message = "Visa Facility not found.";
                    return response;
                }

                // Remove the entity from the DbSet and save changes
                _context.VisaFacilities.Remove(VisaFacilities);
                _context.SaveChanges();

                response.Status = "Success";
                response.Data = VisaFacilities;
                response.Message = "Visa Facility deleted successfully.";
            }
            catch (Exception ex)
            {
                response.Status = "Error";
                response.Data = null;
                response.Message = "An error occurred while deleting the Visa facility: " + ex.Message;
            }

            return response;
        }
        public ResponseModel GetVisaFacilityById(int id)
        {
            var response = new ResponseModel();
            try
            {
                var facility = _context.VisaFacilities.Where(p => p.FacilityId == id)
              .Select(c => new VisaFacility
              {
                  FacilityId = c.FacilityId,
                  FacilityName = c.FacilityName,
                  FacilityDesc = c.FacilityDesc,
                  Icon = c.Icon,
                  Status = c.Status
              })
              .FirstOrDefault();
                if (facility == null)
                {
                    response.Status = "Error";
                    response.Data = null;
                    response.Message = "Visa facility not found.";
                }
                else
                {
                    response.Status = "Success";
                    response.Data = facility;
                    response.Message = "Visa facility retrieved successfully.";
                }
            }
            catch (Exception ex)
            {
                response.Status = "Error";
                response.Data = null;
                response.Message = "Error retrieving facility: " + ex.Message;
            }
            return response;
        }
        public ResponseModel UpdateVisaFacilityStatus(int Id, bool NewStatus)
        {
            ResponseModel responseModel = new ResponseModel();

            try
            {
                var Visatype = _context.VisaFacilities.Find(Id);
                if (Visatype == null)
                {
                    responseModel.Status = StatusEnums.error.ToString();
                    responseModel.Message = "Facility not found.";
                    return responseModel;
                }

                Visatype.Status = NewStatus;
                Visatype.UpdatedBy = GetCurrentUserId();
                Visatype.UpdatedOn = DateTime.Now;

                try
                {
                    _context.SaveChanges();
                    responseModel.Status = StatusEnums.success.ToString();
                    responseModel.Message = "Facility status changed successfully.";
                }
                catch (Exception ex)
                {
                    responseModel.Status = StatusEnums.error.ToString();
                    responseModel.Message = "Database error: " + ex.Message;
                    // Consider logging: _logger.LogError(ex, "Error updating package status");
                }
            }
            catch (Exception ex)
            {
                responseModel.Status = StatusEnums.error.ToString();
                responseModel.Message = "Unexpected error: " + ex.Message;
            }

            return responseModel;
        }

        #endregion Visa Facilities

        #region Visa FacilityMap Methods

        public ResponseModel AddOrUpdateFacilityMap(SaveVisaFacilityMapRequest request)
        {
            var response = new ResponseModel();
            try
            {
                var mapfacility = request.FacilityMap ?? new List<VisaService.FacilityMap>();
                foreach (var facility in mapfacility)
                {
                    if (facility.MapId == 0)
                    {
                        _context.FacilityMaps.Add(facility);
                        response.Message = "Facility Mapping added successfully.";
                    }
                    else
                    {
                        var existing = _context.FacilityMaps.FirstOrDefault(m => m.MapId == facility.MapId);
                        if (existing == null)
                        {
                            _context.FacilityMaps.Add(facility);
                            response.Message = "Facility mapping added successfully (no existing record found).";
                        }
                        else
                        {
                            existing.FacilityId = facility.FacilityId;
                            existing.VisaId = facility.VisaId;
                            existing.Status = facility.Status;
                            response.Message = "Facility Mapping updated successfully.";
                        }
                    }
                }
                _context.SaveChanges();
                response.Status = "success";
                response.Data = mapfacility;
            }
            catch (Exception ex)
            {
                response.Status = "error";
                response.Data = null;
                response.Message = "Error saving facility map: " + ex.Message;
            }
            return response;
        }

        public ResponseModel GetAllFacilityMaps()
        {
            var response = new ResponseModel();
            try
            {
                var list = _context.FacilityMaps.ToList();
                response.Status = "Success";
                response.Data = list;
                response.Message = "Facility maps retrieved successfully.";
            }
            catch (Exception ex)
            {
                response.Status = "Error";
                response.Data = null;
                response.Message = "Error retrieving facility maps: " + ex.Message;
            }
            return response;
        }

        public ResponseModel GetFacilityMapById(int id)
        {
            var response = new ResponseModel();
            try
            {
                var map = _context.FacilityMaps.FirstOrDefault(m => m.MapId == id);
                if (map == null)
                {
                    response.Status = "Error";
                    response.Data = null;
                    response.Message = "Facility map not found.";
                }
                else
                {
                    response.Status = "Success";
                    response.Data = map;
                    response.Message = "Facility map retrieved successfully.";
                }
            }
            catch (Exception ex)
            {
                response.Status = "Error";
                response.Data = null;
                response.Message = "Error retrieving facility map: " + ex.Message;
            }
            return response;
        }

        public ResponseModel DeleteFacilityMap(int id)
        {
            var response = new ResponseModel();
            try
            {
                var map = _context.FacilityMaps.FirstOrDefault(m => m.MapId == id);
                if (map == null)
                {
                    response.Status = "Error";
                    response.Data = null;
                    response.Message = "Facility map not found.";
                    return response;
                }
                _context.FacilityMaps.Remove(map);
                _context.SaveChanges();
                response.Status = "Success";
                response.Data = map;
                response.Message = "Facility map deleted successfully.";
            }
            catch (Exception ex)
            {
                response.Status = "Error";
                response.Data = null;
                response.Message = "Error deleting facility map: " + ex.Message;
            }
            return response;
        }

        #endregion Visa FacilityMap Methods

        #region Visa Banners
        public ResponseModel GetVisaBannres()
        {
            var response = new ResponseModel();
            try
            {
                // Retrieve all Visa types from the VisaDBContext
                var VisaFacilities = _context.VisaBanners.Select(st => new VisaBannerList
                {
                    BannerId = st.Id,  // Include other necessary columns
                    ImagePath = st.ImagePath,
                    MobileImagePath = st.MobileImagePath,
                    Link = st.Link,
                    Alt = st.Alt,
                    Status = st.StatusFlag ? "Active" : "In-Active"
                }).ToList();

                response.Status = "Success";
                response.Data = VisaFacilities;
                response.Message = "Visa Banners retrieved successfully.";
            }
            catch (Exception ex)
            {
                response.Status = "Error";
                response.Data = null;
                response.Message = "An error occurred while retrieving the Visa facilities: " + ex.Message;
            }

            return response;
        }
        public ResponseModel AddOrUpdateVisaBanners(VisaBanner VisaBanner)
        {
            var response = new ResponseModel();
            try
            {
                if (VisaBanner.Id == 0)
                {
                    var activeBanner = _context.VisaBanners.AsNoTracking().Where(st => st.StatusFlag).ToList();
                    var activeBanners = _context.VisaBanners.Where(st => st.StatusFlag).ToList();

                    foreach (var banner in activeBanners)
                    {
                        banner.StatusFlag = false;
                        banner.UpdatedBy = GetCurrentUserId();
                        banner.UpdatedOn = DateTime.Now;
                    }


                    // New entry
                    var newVisaBanners = new VisaBanner
                    {
                        ImagePath = VisaBanner.ImagePath,
                        MobileImagePath = VisaBanner.MobileImagePath,
                        Alt = VisaBanner.Alt,
                        StatusFlag = true,
                        Link = VisaBanner.Link,
                        CreatedBy = GetCurrentUserId(),
                        CreatedOn = DateTime.Now,
                    };

                    _context.VisaBanners.Add(newVisaBanners);
                    response.Message = "Visa Banner added successfully.";
                }
                else
                {
                    var existingType = _context.VisaBanners.FirstOrDefault(st => st.Id == VisaBanner.Id);
                    if (existingType == null)
                    {
                        response.Status = "Error";
                        response.Message = "Visa Banner not found.";
                        return response;
                    }

                    // Update existing
                    existingType.Alt = VisaBanner.Alt;
                    existingType.Link = VisaBanner.Link;
                    existingType.UpdatedBy = GetCurrentUserId();
                    existingType.UpdatedOn = DateTime.Now;

                    if (!string.IsNullOrWhiteSpace(VisaBanner.ImagePath))
                    {
                        existingType.ImagePath = VisaBanner.ImagePath;
                    }
                    if (!string.IsNullOrWhiteSpace(VisaBanner.MobileImagePath))
                    {
                        existingType.MobileImagePath = VisaBanner.MobileImagePath;
                    }

                    response.Message = "Visa Banner updated successfully.";
                }

                _context.SaveChanges();
                response.Status = "Success";
            }
            catch (Exception ex)
            {
                response.Status = "Error";
                response.Data = null;
                response.Message = "An error occurred while adding/updating the Visa Banner: " + ex.Message;
            }

            return response;
        }


        public ResponseModel UpdateVisaBannerStatus(int Id, bool NewStatus)
        {
            ResponseModel responseModel = new ResponseModel();

            try
            {
                var Visatype = _context.VisaBanners.Find(Id);
                if (Visatype == null)
                {
                    responseModel.Status = StatusEnums.error.ToString();
                    responseModel.Message = "Banner not found.";
                    return responseModel;
                }

                Visatype.StatusFlag = NewStatus;
                Visatype.UpdatedBy = GetCurrentUserId();
                Visatype.UpdatedOn = DateTime.Now;

                try
                {
                    _context.SaveChanges();
                    responseModel.Status = StatusEnums.success.ToString();
                    responseModel.Message = "Banner status changed successfully.";
                }
                catch (Exception ex)
                {
                    responseModel.Status = StatusEnums.error.ToString();
                    responseModel.Message = "Database error: " + ex.Message;
                    // Consider logging: _logger.LogError(ex, "Error updating package status");
                }
            }
            catch (Exception ex)
            {
                responseModel.Status = StatusEnums.error.ToString();
                responseModel.Message = "Unexpected error: " + ex.Message;
            }

            return responseModel;
        }
        public ResponseModel GetVisaBannerById(int id)
        {
            var response = new ResponseModel();
            try
            {
                var facility = _context.VisaBanners.Where(p => p.Id == id)
              .Select(c => new VisaBanner
              {
                  Id = c.Id,
                  ImagePath = c.ImagePath,
                  MobileImagePath = c.MobileImagePath,
                  Link = c.Link,
                  Alt = c.Alt,
                  StatusFlag = c.StatusFlag
              })
              .FirstOrDefault();
                if (facility == null)
                {
                    response.Status = "Error";
                    response.Data = null;
                    response.Message = "Visa Banner not found.";
                }
                else
                {
                    response.Status = "Success";
                    response.Data = facility;
                    response.Message = "Visa Banner retrieved successfully.";
                }
            }
            catch (Exception ex)
            {
                response.Status = "Error";
                response.Data = null;
                response.Message = "Error retrieving Banner: " + ex.Message;
            }
            return response;
        }
        #endregion
    }
}
