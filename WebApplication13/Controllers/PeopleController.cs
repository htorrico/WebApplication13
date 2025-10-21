using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using WebApplication13.Models;

namespace WebApplication13.Controllers
{
    public class PeopleController : Controller
    {
        // GET: People
        
        public ActionResult Index()
        {

            if (Session["people"]==null)
            {
                List<PersonModel> people = new List<PersonModel>();
                people = new List<PersonModel>
            {
                new PersonModel { Id = 1, FirstName = "John", LastName = "Doe" },
                new PersonModel { Id = 2, FirstName = "Jane", LastName = "Smith" },
                new PersonModel { Id = 3, FirstName = "Michael", LastName = "Johnson" }
            };


                Session["people"] = people;
                return View(people);
            }
            else
            {
                return View(Session["people"]);
            }


        

         
        }

        // GET: People/Details/5
        public ActionResult Details(int id)
        {
            return View();
        }

        // GET: People/Create        
        public ActionResult Create()
        {
            return View();
        }

        // POST: People/Create
        [HttpPost]
        public ActionResult Create(PersonModel model)
        {
            try
            {
                // TODO: Add insert logic here

            ( (List<PersonModel>)Session["people"]).Add(model);

                return RedirectToAction("Index");
            }
            catch
            {
                return View();
            }
        }

        // GET: People/Edit/5
        public ActionResult Edit(int id)
        {

            PersonModel model =
                ((List<PersonModel>)Session["people"]).FirstOrDefault(p => p.Id == id);



            return View(model);
        }

        // POST: People/Edit/5
        [HttpPost]
        public ActionResult Edit(int id, PersonModel model)
        {
            try
            {

                PersonModel person =
                ((List<PersonModel>)Session["people"]).FirstOrDefault(p => p.Id == id);

                person.LastName = model.LastName;
                person.FirstName = model.FirstName;


                // TODO: Add update logic here

                return RedirectToAction("Index");
            }
            catch
            {
                return View();
            }
        }

        // GET: People/Delete/5
        public ActionResult Delete(int id)
        {
            return View();
        }

        // POST: People/Delete/5
        [HttpPost]
        public ActionResult Delete(int id, PersonModel model)
        {
            try
            {
                // TODO: Add delete logic here

                return RedirectToAction("Index");
            }
            catch
            {
                return View();
            }
        }
    }
}
